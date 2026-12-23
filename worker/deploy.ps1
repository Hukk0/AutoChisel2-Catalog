# Выкладка воркера. Токен берётся из access.local (его пишет access.ps1 -What cloudflare).
#   -DryRun   только собрать, ничего не выкладывать, токен не нужен
param([switch]$DryRun)
$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$env:WRANGLER_SEND_METRICS = 'false'
if ($DryRun) { & npx --yes wrangler@4 deploy --dry-run; exit $LASTEXITCODE }
if (-not (Test-Path -LiteralPath 'access.local')) { Write-Host 'Сначала: access.ps1 -What cloudflare' -ForegroundColor Red; exit 1 }
$saved = @{}
foreach ($line in Get-Content -LiteralPath 'access.local') { $k, $v = $line.Split('=', 2); $saved[$k] = $v }
$env:CLOUDFLARE_ACCOUNT_ID = $saved.ACCOUNT
$env:CLOUDFLARE_API_TOKEN = [Net.NetworkCredential]::new('', (ConvertTo-SecureString $saved.TOKEN)).Password
try { & npx --yes wrangler@4 deploy } finally { $env:CLOUDFLARE_API_TOKEN = $null }
exit $LASTEXITCODE
