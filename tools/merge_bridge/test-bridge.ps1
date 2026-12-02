$ErrorActionPreference = 'Stop'
$output = Join-Path $env:TEMP ('bongo-merge-fixture-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $output | Out-Null
$cache = Join-Path $PSScriptRoot '..\..\artifacts\merge-bridge\newtonsoft-13.0.3'
$zip = Join-Path $PSScriptRoot '..\..\artifacts\merge-bridge\newtonsoft-13.0.3.zip'
if (-not (Test-Path -LiteralPath $zip)) {
    New-Item -ItemType Directory -Force (Split-Path $zip -Parent) | Out-Null
    Invoke-WebRequest -Uri 'https://api.nuget.org/v3-flatcontainer/newtonsoft.json/13.0.3/newtonsoft.json.13.0.3.nupkg' -OutFile $zip
}
if ((Get-FileHash -LiteralPath $zip).Hash -ne '872FC189E638AB1056555B03AAA38F68BCB54286E221AA646EB1129BABF63C77') { throw 'Unexpected fixture JSON package' }
if (-not (Test-Path (Join-Path $cache 'lib\net45\Newtonsoft.Json.dll'))) {
    Expand-Archive -LiteralPath $zip -DestinationPath $cache
}
$json = Join-Path $cache 'lib\net45\Newtonsoft.Json.dll'
Add-Type -Path (Join-Path $PSScriptRoot '..\..\artifacts\compatibility\Mono.Cecil.dll')
foreach ($mode in 'legacy','current') {
    $modeOutput = Join-Path $output $mode
    New-Item -ItemType Directory $modeOutput | Out-Null
    Copy-Item -LiteralPath $json -Destination $modeOutput
    $define = if ($mode -eq 'current') { '/define:NEW_GAME' } else { '/define:LEGACY_GAME' }
    & "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe $define "/out:$modeOutput\Fixture.exe" "/reference:$json" (Join-Path $PSScriptRoot 'Bridge.cs') (Join-Path $PSScriptRoot 'BridgeFixture.cs') (Join-Path $PSScriptRoot 'ChestFixtureBindings.cs') (Join-Path $PSScriptRoot 'ChestFixture.cs')
    if ($LASTEXITCODE -ne 0) { throw "$mode fixture compilation failed" }
$rp = [Mono.Cecil.ReaderParameters]::new(); $rp.ReadWrite = $true
$a = [Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $modeOutput 'Fixture.exe'),$rp)
try {
    if ($mode -eq 'legacy') {
        $closure = $a.MainModule.GetTypes() | Where-Object FullName -EQ 'BongoCat.ItemExchange/Closure'
        $closure.Name = '<>c__DisplayClass54_0'
        ($closure.Methods | Where-Object Name -EQ 'Complete').Name = '<ExchangeRoutine>b__2'
    } else {
        $closure = $a.MainModule.GetTypes() | Where-Object FullName -EQ 'BongoCat.Steam.Exchanges.ExchangeTransaction/Receipt'
        $closure.Name = '<>c__DisplayClass2_1'
        ($closure.Methods | Where-Object Name -EQ 'Complete').Name = '<Run>b__1'
        $routine = $a.MainModule.GetTypes() | Where-Object FullName -EQ 'BongoCat.Steam.Exchanges.ExchangeTransaction/RunRoutine'
        $routine.Name = '<Run>d__2'
        ($routine.Fields | Where-Object Name -EQ 'Owner').Name = '<>4__this'
    }
    $a.Write()
} finally { $a.Dispose() }
Write-Output "Testing $mode game contract"
& (Join-Path $modeOutput 'Fixture.exe')
if ($LASTEXITCODE -ne 0) { throw "$mode bridge fixture failed" }
# A separate disposable fixture directory keeps the legacy consumption ledger intact.
$interactiveOutput = Join-Path $modeOutput 'interactive'
New-Item -ItemType Directory $interactiveOutput | Out-Null
Copy-Item -LiteralPath (Join-Path $modeOutput 'Fixture.exe'), (Join-Path $modeOutput 'Newtonsoft.Json.dll') -Destination $interactiveOutput
& (Join-Path $interactiveOutput 'Fixture.exe') --interactive
if ($LASTEXITCODE -ne 0) { throw "$mode interactive bridge fixture failed" }
if ($mode -eq 'current') {
    foreach ($boundary in 'owner','items','iterations','selection','settings','favorite','event','callback','extra-handle','no-handle','deferred-foreign','failed-result','duplicate-result','post-attach-foreign') {
        $boundaryOutput = Join-Path $modeOutput $boundary
        New-Item -ItemType Directory $boundaryOutput | Out-Null
        Copy-Item -LiteralPath (Join-Path $modeOutput 'Fixture.exe'), (Join-Path $modeOutput 'Newtonsoft.Json.dll') -Destination $boundaryOutput
        & (Join-Path $boundaryOutput 'Fixture.exe') "--transaction-boundary=$boundary"
        if ($LASTEXITCODE -ne 0) { throw "$boundary transaction boundary fixture failed" }
    }
}
}
$resolvedOutput = [IO.Path]::GetFullPath($output)
$resolvedTemp = [IO.Path]::GetFullPath($env:TEMP).TrimEnd('\') + '\'
if (-not $resolvedOutput.StartsWith($resolvedTemp, [StringComparison]::OrdinalIgnoreCase) -or
    [IO.Path]::GetFileName($resolvedOutput) -notmatch '^bongo-merge-fixture-[a-f0-9]{32}$') { throw 'Unexpected fixture cleanup path' }
Remove-Item -LiteralPath $resolvedOutput -Recurse
if (Test-Path -LiteralPath $resolvedOutput) { throw 'Fixture cleanup did not remove its temporary directory' }
