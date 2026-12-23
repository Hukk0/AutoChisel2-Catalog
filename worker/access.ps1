# Ввод токенов. Ввод скрытый, на экран и в чат ничего не попадает.
#   -What cloudflare   проверить токен и сохранить в access.local (зашифрован, открыть может только этот пользователь Windows)
#   -What github       проверить токен и передать его воркеру; на этом компьютере он не сохраняется
param([Parameter(Mandatory)][ValidateSet('cloudflare', 'github')][string]$What)
$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$file = Join-Path $PSScriptRoot 'access.local'
$cf = 'https://api.cloudflare.com/client/v4'
$repo = 'Hukk0/AutoChisel2-Catalog'
$worker = 'autochisel2-catalog'

function Show-Text($secure) { [Net.NetworkCredential]::new('', $secure).Password.Trim() }
function Stop-Here($text) { Write-Host ''; Write-Host $text -ForegroundColor Red; exit 1 }
function Read-Token($prompt) {
  $t = Show-Text (Read-Host $prompt -AsSecureString)
  if (-not $t) { Stop-Here 'Пусто, ничего не изменено.' }
  if ($t -notmatch '^[\x21-\x7E]+$') { Stop-Here 'В токене лишние символы: скопируйте его ещё раз.' }
  $t
}
# Ответ или $null; код ошибки в $script:status.
function Get-Answer($method, $url, $token, $body) {
  $script:status = 200
  $p = @{ Method = $method; Uri = $url; Headers = @{ Authorization = "Bearer $token" }; UserAgent = 'AutoChisel2-Catalog'; UseBasicParsing = $true }
  if ($body) { $p.Body = $body; $p.ContentType = 'application/json' }
  try { Invoke-RestMethod @p } catch {
    $script:status = 0
    if ($_.Exception.PSObject.Properties['Response'] -and $_.Exception.Response) { $script:status = [int]$_.Exception.Response.StatusCode }
    $null
  }
}

Write-Host ''
if ($What -eq 'cloudflare') {
  $token = Read-Token 'Токен Cloudflare (вставьте и нажмите Enter, символы не видны или видны как *)'
  $a = Get-Answer GET "$cf/accounts?per_page=50" $token
  if ($script:status -eq 0) { Stop-Here 'Нет связи с Cloudflare. Проверьте интернет и повторите.' }
  $list = @(if ($a) { $a.result })
  if ($list.Count -eq 1) { $id = $list[0].id }
  elseif ($list.Count -gt 1) {
    for ($i = 0; $i -lt $list.Count; $i++) { Write-Host "  $($i + 1). $($list[$i].name)" }
    $n = 0
    if (-not [int]::TryParse((Read-Host 'Токен видит несколько аккаунтов. Номер нужного'), [ref]$n) -or $n -lt 1 -or $n -gt $list.Count) { Stop-Here 'Нет такого номера.' }
    $id = $list[$n - 1].id
  }
  else { $id = (Read-Host 'Account ID (32 символа, показан рядом с токеном или на странице Workers)').Trim() }
  if ($id -notmatch '^[0-9a-f]{32}$') { Stop-Here 'Это не Account ID: в нём 32 символа, цифры и буквы a-f.' }
  $null = Get-Answer GET "$cf/accounts/$id/workers/scripts" $token
  if ($script:status -ne 200) { Stop-Here "Токен не подошёл (код $script:status). Нужен шаблон Edit Cloudflare Workers." }
  $sub = Get-Answer GET "$cf/accounts/$id/workers/subdomain" $token
  $key = ConvertFrom-SecureString (ConvertTo-SecureString $token -AsPlainText -Force)
  Set-Content -LiteralPath $file -Value "ACCOUNT=$id", "TOKEN=$key" -Encoding ascii
  Write-Host 'Токен подошёл и сохранён.' -ForegroundColor Green
  if ($sub -and $sub.result.subdomain) { Write-Host "Адрес воркера: https://$worker.$($sub.result.subdomain).workers.dev" }
  else { Write-Host 'Осталось одно: откройте в панели Cloudflare раздел Workers & Pages, там аккаунт получит адрес workers.dev.' -ForegroundColor Yellow }
}
else {
  if (-not (Test-Path -LiteralPath $file)) { Stop-Here 'Сначала введите токен Cloudflare.' }
  $saved = @{}
  foreach ($line in Get-Content -LiteralPath $file) { $k, $v = $line.Split('=', 2); $saved[$k] = $v }
  $cfToken = Show-Text (ConvertTo-SecureString $saved.TOKEN)
  $token = Read-Token 'Токен GitHub (вставьте и нажмите Enter, символы не видны или видны как *)'
  if ($token -notlike 'github_pat_*') { Stop-Here 'Нужен Fine-grained token, он начинается с github_pat_. Обычный (ghp_) открывает все репозитории сразу.' }
  $null = Get-Answer GET "https://api.github.com/repos/$repo/pulls?per_page=1" $token
  if ($script:status -ne 200) { Stop-Here "Токен не видит заявки репозитория $repo (код $script:status). Проверьте выбранный репозиторий и право Pull requests." }
  # Пустой запрос: 422 = писать можно, данных нет; 403 или 404 = нет права. Ничего не создаёт.
  foreach ($c in @(@('git/refs', 'Contents'), @('pulls', 'Pull requests'))) {
    $null = Get-Answer POST "https://api.github.com/repos/$repo/$($c[0])" $token '{}'
    if ($script:status -ne 422) { Stop-Here "Токену не хватает права $($c[1]): Read and write (код $script:status)." }
  }
  $body = @{ name = 'GITHUB_TOKEN'; text = $token; type = 'secret_text' } | ConvertTo-Json
  $null = Get-Answer PUT "$cf/accounts/$($saved.ACCOUNT)/workers/scripts/$worker/secrets" $cfToken $body
  if ($script:status -ne 200) { Stop-Here "Cloudflare не принял секрет (код $script:status). Воркер уже выложен?" }
  Write-Host 'Токен подошёл и передан воркеру.' -ForegroundColor Green
}
Write-Host 'Напишите Claude: «готово».'
