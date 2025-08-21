param(
  [switch]$OpenReport,
  [switch]$OpenWeb,
  [switch]$DumpResultsLogs
)

# Try to detect the published port (works with dynamic mapping)
$hostPort = $null
try {
  $portInfo = docker compose port qodana 8080 2>$null
  if ($LASTEXITCODE -eq 0 -and $portInfo) {
    $parts = $portInfo -split ":", 2
    if ($parts.Count -eq 2) { $hostPort = $parts[1].Trim() }
  }
} catch { }

if ($hostPort) {
  $url = "http://localhost:$hostPort"
  Write-Host "Qodana web report (live): $url" -ForegroundColor Yellow
  if ($OpenWeb) {
    Write-Host "Opening $url" -ForegroundColor Green
    Start-Process $url
  }
} else {
  Write-Host "No published port found. Set QODANA_PORT or ensure the qodana container is running." -ForegroundColor DarkYellow
}

Write-Host "Following Qodana logs (Ctrl+C to stop)..." -ForegroundColor Cyan
docker compose logs -f --tail=200 qodana

if ($DumpResultsLogs) {
  $logsDir = Join-Path -Path (Resolve-Path ".") -ChildPath ".qodana\logs"
  if (Test-Path $logsDir) {
    Write-Host "`n--- Qodana results logs (.qodana\logs) ---" -ForegroundColor Cyan
    Get-ChildItem $logsDir -Filter *.log -Recurse | Sort-Object LastWriteTime -Descending | Select-Object -First 5 | ForEach-Object {
      Write-Host "`n### $($_.FullName)" -ForegroundColor Yellow
      Get-Content $_.FullName -Tail 200
    }
  } else {
    Write-Warning "Results logs not found at $logsDir. Run the container first."
  }
}

if ($OpenReport) {
  $report = Join-Path -Path (Resolve-Path ".") -ChildPath ".qodana\report\index.html"
  if (Test-Path $report) {
    Write-Host "Opening report: $report" -ForegroundColor Green
    Start-Process $report
  } else {
    Write-Warning "Report not found at $report. Run the container first."
  }
}
