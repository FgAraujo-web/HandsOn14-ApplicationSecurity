$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
dotnet build HandsOn14.ApplicationSecurity.slnx --no-incremental
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
dotnet test HandsOn14.ApplicationSecurity.slnx --no-build --collect:"XPlat Code Coverage" --results-directory TestResults -- DataCollectionRunSettings.DataCollectors.DataCollector.Configuration.Format=opencover
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
dotnet list HandsOn14.ApplicationSecurity.slnx package --vulnerable --include-transitive
exit $LASTEXITCODE
