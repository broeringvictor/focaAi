param(
  [switch]$NoOpen
)

# Prefer Qodana CLI; fall back to Docker
$cli = Get-Command qodana -ErrorAction SilentlyContinue
$docker = Get-Command docker -ErrorAction SilentlyContinue

$resultsDir = Join-Path -Path $PSScriptRoot -ChildPath "..\.qodana" | Resolve-Path -ErrorAction SilentlyContinue
if (-not $resultsDir) {
  New-Item -ItemType Directory -Force -Path (Join-Path $PSScriptRoot "..\.qodana") | Out-Null
}

if ($cli) {
  Write-Host "Running Qodana via CLI..."
  qodana scan --cache-dir ./.qodana/cache --results-dir ./.qodana
}
elseif ($docker) {
  Write-Host "Running Qodana via Docker..."
  docker run --pull always --rm `
    -v ${PWD}:/data/project `
    -v ${PWD}/.qodana:/data/results `
    -v ${PWD}/.qodana/cache:/data/cache `
    -e QODANA_SHOW_REPORT=true `
    jetbrains/qodana-dotnet:latest
}
else {
  Write-Error "Neither Qodana CLI nor Docker found on PATH. Install one of them and retry."
  exit 1
}

if (-not $NoOpen) {
  $report = Join-Path -Path (Join-Path $PSScriptRoot "..\.qodana") -ChildPath "report\index.html"
  if (Test-Path $report) {
    Start-Process $report
  } else {
    Write-Host "Report not found at $report (perhaps the run failed or produced no report)."
  }
}

