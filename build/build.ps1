$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$dist = Join-Path $root 'dist'

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }

# 1. Les tests d'abord : un build qui casse une règle ne doit pas produire de ressource
dotnet test (Join-Path $root 'Afov.Weather.slnx') -c Release
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }

# 2. Les DLL serveur et client
dotnet publish (Join-Path $root 'src/Afov.Weather.Server') -c Release -o (Join-Path $dist 'server')
if ($LASTEXITCODE -ne 0) { throw 'Server publish failed' }
dotnet publish (Join-Path $root 'src/Afov.Weather.Client') -c Release -o (Join-Path $dist 'client')
if ($LASTEXITCODE -ne 0) { throw 'Client publish failed' }

# 3. Config et manifeste
Copy-Item (Join-Path $root 'config') (Join-Path $dist 'config') -Recurse
Copy-Item (Join-Path $root 'fxmanifest.lua') $dist

Write-Host "Resource built in $dist"