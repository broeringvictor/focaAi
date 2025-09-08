using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Serilog;

namespace FocaAi.WebApi.Middleware;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly PerformanceLoggingOptions _opts;

    // Extended ignore list and will also skip by extension/prefix logic
    private static readonly HashSet<string> _exactIgnore = new(StringComparer.OrdinalIgnoreCase)
    { "/health","/","/favicon.ico" };

    private static readonly string[] _prefixIgnore =
    { "/scalar", "/swagger", "/static", "/assets", "/openapi" };

    private static readonly string[] _extIgnore =
    { ".js", ".css", ".png", ".jpg", ".jpeg", ".gif", ".svg", ".ico", ".woff", ".woff2", ".map" };

    private const long ByteMeasureThreshold = 2L * 1024 * 1024; // 2 MB cap count

    public RequestLoggingMiddleware(RequestDelegate next, IOptions<PerformanceLoggingOptions> options)
    { _next = next; _opts = options.Value ?? new PerformanceLoggingOptions(); }

    public async Task InvokeAsync(HttpContext context)
    {
        var rawPath = context.Request.Path.HasValue ? context.Request.Path.Value! : string.Empty;
        var path = NormalizePath(rawPath);
        if (ShouldSkip(path)) { await _next(context); return; }

        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        var fullPath = path + (context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty);

        var originalBody = context.Response.Body;
        CountingStream? countingStream = null;
        if (ShouldMeasure(method)) { countingStream = new CountingStream(originalBody, ByteMeasureThreshold); context.Response.Body = countingStream; }

        try { await _next(context); }
        catch (Exception ex)
        {
            sw.Stop();
            var bytesErr = countingStream?.BytesWritten ?? 0;
            Log.ForContext("ElapsedMs", sw.Elapsed.TotalMilliseconds)
               .ForContext("Bytes", bytesErr)
               .Error(ex, "HTTP {Method} {Path} failed {StatusCode}", method, fullPath, context.Response?.StatusCode);
            throw;
        }
        finally { if (countingStream is not null) context.Response.Body = originalBody; }

        sw.Stop();
        var status = context.Response?.StatusCode ?? 0;
        var bytes = countingStream?.BytesWritten ?? 0;
        // Only log API 404 (skip static / docs 404)
        if (status == 404 && !fullPath.StartsWith("/api", StringComparison.OrdinalIgnoreCase)) return;

        var level = ComputeLevel(status, sw.Elapsed.TotalMilliseconds);

        // Sampling fast successes (2xx/3xx) below SLA/fast threshold
        if (status < 400 && level == Serilog.Events.LogEventLevel.Debug)
        {
            var fastCut = _opts.FastSuccessCutoffMs <= 0 ? 50 : _opts.FastSuccessCutoffMs;
            if (sw.Elapsed.TotalMilliseconds < fastCut)
            {
                var rate = _opts.FastSuccessSampleRate <= 0 ? 5 : _opts.FastSuccessSampleRate;
                if (Random.Shared.Next(rate) != 0) return; // skip
            }
        }

        Log.ForContext("ElapsedMs", sw.Elapsed.TotalMilliseconds)
           .ForContext("Bytes", bytes)
           .Write(level, "HTTP {Method} {Path} responded {StatusCode}", method, fullPath, status);
    }

    private static string NormalizePath(string path)
    { if (string.IsNullOrEmpty(path)) return "/"; if (path.Length > 1 && path.EndsWith('/')) return path.TrimEnd('/'); return path; }

    private static bool ShouldSkip(string path)
    {
        if (_exactIgnore.Contains(path)) return true;
        foreach (var p in _prefixIgnore) if (path.StartsWith(p, StringComparison.OrdinalIgnoreCase)) return true;
        foreach (var ext in _extIgnore) if (path.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    private static bool ShouldMeasure(string method) => !HttpMethods.IsHead(method);

    private Serilog.Events.LogEventLevel ComputeLevel(int status, double elapsedMs)
    {
        var sla = _opts.SlaMs <= 0 ? 500 : _opts.SlaMs;
        if (status >= 500) return Serilog.Events.LogEventLevel.Error;
        if (status == 401 || status == 403) return Serilog.Events.LogEventLevel.Information;
        if (status >= 400) return Serilog.Events.LogEventLevel.Debug;
        if (status == 304 || status == 204) return Serilog.Events.LogEventLevel.Debug;
        if (elapsedMs < sla) return Serilog.Events.LogEventLevel.Debug;
        return Serilog.Events.LogEventLevel.Information;
    }

    private sealed class CountingStream : Stream
    { private readonly Stream _inner; private readonly long _threshold; private bool _exceeded; public long BytesWritten { get; private set; }
      public CountingStream(Stream inner, long threshold){ _inner=inner; _threshold=threshold; }
      public override bool CanRead=>false; public override bool CanSeek=>false; public override bool CanWrite=>true; public override long Length=>_inner.Length; public override long Position{ get=>_inner.Position; set=>throw new NotSupportedException(); }
      public override void Flush()=>_inner.Flush(); public override Task FlushAsync(CancellationToken cancellationToken)=>_inner.FlushAsync(cancellationToken);
      public override int Read(byte[] buffer,int offset,int count)=>throw new NotSupportedException(); public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException(); public override void SetLength(long value)=>_inner.SetLength(value);
      private void Count(long delta){ if(_exceeded)return; BytesWritten+=delta; if(BytesWritten>_threshold){ BytesWritten=_threshold+1; _exceeded=true; } }
      public override void Write(byte[] buffer,int offset,int count){ Count(count); _inner.Write(buffer,offset,count);} 
      public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken=default){ Count(buffer.Length); await _inner.WriteAsync(buffer,cancellationToken);} 
      public override void WriteByte(byte value){ Count(1); _inner.WriteByte(value);} }
}

public sealed class PerformanceLoggingOptions
{ public int SlaMs { get; set; } = 500; public int FastSuccessSampleRate { get; set; } = 5; public int FastSuccessCutoffMs { get; set; } = 50; }
