param([Parameter(Mandatory)][ValidatePattern('^[a-zA-Z0-9_-]+$')][string]$Vaihe)
$ErrorActionPreference = 'Stop'
if (!(Test-Path -LiteralPath 'project.godot') -or !(Test-Path -LiteralPath 'docs/siirto/NYT.md')) {throw 'Aja projektin juuressa.'}
$root = git rev-parse --show-toplevel
if ($LASTEXITCODE -ne 0 -or (Resolve-Path $root).Path -ne (Get-Location).Path) {throw 'Tarkista Git-juuri.'}
$status = git status --porcelain --untracked-files=all
if ($LASTEXITCODE -ne 0 -or $status) {throw 'Työpuu ei ole puhdas. Tarkista myös uudet tiedostot.'}
$commit = git rev-parse --verify HEAD
if ($LASTEXITCODE -ne 0) {throw 'Commit puuttuu.'}
$paths = git ls-tree -r --name-only $commit
if ($LASTEXITCODE -ne 0 -or $paths -notcontains "docs/siirto/vaiheet/$Vaihe.md") {throw 'Vaiheraportti puuttuu HEADista.'}
if ($paths -match '(^|/)(\.godot|bin|obj|\.env)(/|$)|\.(pfx|pem|key)$') {throw 'Tarkista välimuistit ja arkaluonteiset tiedostot.'}
$file = Join-Path (Split-Path $root -Parent) ("Aura_"+$Vaihe+"_"+$commit.Substring(0,12)+".zip")
if ((Test-Path $file) -or (Test-Path "$file.sha256")) {throw 'Paketti on jo olemassa.'}
git archive --format=zip "--output=$file" $commit
if ($LASTEXITCODE -ne 0) {throw 'Pakkaus epäonnistui.'}
$hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
"$hash  $(Split-Path $file -Leaf)" | Set-Content -Encoding ascii -LiteralPath "$file.sha256"
Write-Output "$commit $hash $file"
