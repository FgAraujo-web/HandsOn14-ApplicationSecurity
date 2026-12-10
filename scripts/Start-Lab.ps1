param([ValidateSet('BEFORE','AFTER')][string]$Mode = 'AFTER')
Set-Location (Join-Path $PSScriptRoot '..')
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Lab__Before = ($Mode -eq 'BEFORE').ToString()
try { dotnet run --project HandsOn14.Api --no-launch-profile -- --urls http://127.0.0.1:5214 }
finally { Remove-Item Env:Lab__Before -ErrorAction SilentlyContinue; Remove-Item Env:ASPNETCORE_ENVIRONMENT -ErrorAction SilentlyContinue }
