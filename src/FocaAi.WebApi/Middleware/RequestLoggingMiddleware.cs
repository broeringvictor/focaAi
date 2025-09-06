using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;

namespace FocaAi.WebApi.Middleware;

public sealed class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly HashSet<string> _pathsToIgnore = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/scalar", "/" , "/favicon.ico"
    };
    private const long ByteMeasureThreshold = 2L * 1024 * 1024; // 2 MB

    public RequestLoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.HasValue ? context.Request.Path.Value! : string.Empty;
        if (_pathsToIgnore.Contains(path))
        {
            await _next(context);
            return;
        }

        var sw = Stopwatch.StartNew();
        var method = context.Request.Method;
        // obtain correlation id from context (pushed earlier by CorrelationIdMiddleware)
        var correlationId = context.Items.TryGetValue(CorrelationIdMiddleware.HeaderName, out var cidObj)
            ? cidObj as string
            : context.Request.Headers.TryGetValue(CorrelationIdMiddleware.HeaderName, out var hv) ? hv.ToString() : null;

        var originalBody = context.Response.Body;
        var countingStream = new CountingStream(originalBody);
        context.Response.Body = countingStream;

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            sw.Stop();
            var fullPathErr = path + (context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty);
            var bytesErr = countingStream.BytesWritten;
            var userIdErr = GetUserId(context) ?? "anon";
            Log.Error(ex,
                "HTTP {Method} {Path} cid={CorrelationId} failed {StatusCode} in {ElapsedMs} ms ({Bytes} bytes) user={UserId}",
                method,
                fullPathErr,
                correlationId,
                context.Response?.StatusCode,
                sw.Elapsed.TotalMilliseconds,
                FormatBytes(bytesErr),
                userIdErr);
            throw;
        }
        finally
        {
            context.Response.Body = originalBody;
        }

        sw.Stop();
        var status = context.Response?.StatusCode ?? 0;
        var fullPath = path + (context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty);
        var bytes = countingStream.BytesWritten;

        if (status == 404 && !fullPath.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
            return;

        var level = status >= 500 ? Serilog.Events.LogEventLevel.Error
                   : (status == 401 || status == 403) ? Serilog.Events.LogEventLevel.Information
                   : status >= 400 ? Serilog.Events.LogEventLevel.Debug
                   : Serilog.Events.LogEventLevel.Information;

        var userId = GetUserId(context) ?? "anon";

        Log.Write(level,
            "HTTP {Method} {Path} cid={CorrelationId} responded {StatusCode} in {ElapsedMs} ms ({Bytes} bytes) user={UserId}",
            method,
            fullPath,
            correlationId,
            status,
            sw.Elapsed.TotalMilliseconds,
            FormatBytes(bytes),
            userId);
    }

    private static string FormatBytes(long bytes) =>
        bytes > ByteMeasureThreshold ? $">={ByteMeasureThreshold}"
        : bytes.ToString();

    private static string? GetUserId(HttpContext ctx)
    {
        if (ctx.User?.Identity?.IsAuthenticated != true) return null;
        return ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? ctx.User.FindFirst("sub")?.Value
               ?? ctx.User.FindFirst("id")?.Value;
    }

    private sealed class CountingStream : Stream
    {
        private readonly Stream _inner;
        public long BytesWritten { get; private set; }
        public CountingStream(Stream inner) => _inner = inner;
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _inner.Length;
        public override long Position { get => _inner.Position; set => throw new NotSupportedException(); }
        public override void Flush() => _inner.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => _inner.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count)
        {
            BytesWritten += count;
            _inner.Write(buffer, offset, count);
        }
        public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            BytesWritten += buffer.Length;
            await _inner.WriteAsync(buffer, cancellationToken);
        }
#if NETSTANDARD2_0 || NETFRAMEWORK
        public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state)
        {
            BytesWritten += count;
            return _inner.BeginWrite(buffer, offset, count, callback, state);
        }
        public override void EndWrite(IAsyncResult asyncResult) => _inner.EndWrite(asyncResult);
#endif
        public override void WriteByte(byte value)
        {
            BytesWritten += 1;
            _inner.WriteByte(value);
        }
    }
}
