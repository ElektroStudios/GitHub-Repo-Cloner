# Testing and verification

- Preserve xUnit v3, existing SDK test project and Core InternalsVisibleTo. At inspected revision: 20 Fact attributes and 11 Theory attributes, including NET48-only cases; not executed case totals. Test project references Core; net48 links TokenStore and ForkCheckBox source directly rather than referencing the full GUI. Do not claim these linked-source tests prove GUI integration or resources. Respect actual conditional compilation.
- Additional v1.1 regression coverage: optional catalog metadata and archive filtering; immutable selected catalog and cancellation; per-repository results and updated counters; no deletion of existing paths after an update failure; safe clone arguments; cumulative transfer accounting and culture-independent Git units. Extend real local Git tests for mismatch, dirty/divergent history, detached HEAD and fast-forward where native tooling is available. Never call remote GitHub for routine tests. No new appearance-only regression tests without explicit authorization.
- `BatchTests`: FakeGit, FakeCatalog, Recorder, TemporaryFolder, injected pause. Assert exact waits (0/0/1 for 0/1/2 actual downloads infterspersed with existing paths), counts, collision, fork selection, fresh staging retries, cancellation and ownership. `CatalogTests`: fake HttpMessageHandler, injected clock and delay; use test tokens only; assert headers, retry semantics, cancellation and invalid JSON.
- `GitFormatTests`: owner/name validation, quoted native arguments, progress and final size updates. `GitCancellationTests`: real Git executable plus loopback only, bounded waits. Verify both cancellation responsiveness and cleanup before task completion. `ForkCheckBoxTests`: NET48 rendering over reused buffer; `TokenTests`: malformed token plus NET48 temporary HKCU/DPAPI roundtrip, corruption, replacement and removal. Preserve existing runner compatibility; isolate shared state and UI on STA if adding tests that require it.
- Use synthetic catalog fixtures, temporary roots, injected pauses/clocks and deterministic synchronization rather than fixed sleeps. Real Git tests must use a trusted local executable and only owned local resources. No real credentials, real GitHub requests, arbitrary remote repos, production registry writes or modification of existing checkout. Never weaken assertions, change platform conditionals or skip failing tests merely to obtain a green result. Check regression reproduces on old implementation where practical.

## Windows verification (PowerShell 5.1, from repository root)
Use installed Visual Studio MSBuild with .slnx support, net48 targeting pack, compatible .NET SDK, Git for Windows and restored packages. Discover actual tools first. Use a developer shell or vswhere if MSBuild is not on PATH. Respect static-only requests; do not install tools or download packages against explicit constraints. Example commands (not an executed result):

```powershell
$solution = 'Source\GitHub Repo Cloner.slnx'
$tests = 'Source\Tests\Cloner.Tests.vbproj'
dotnet restore $solution
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
msbuild $solution /p:Configuration=Release /maxcpucount
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
# Use a unique results directory. Capture output and actual exit code.
$results = Join-Path ([IO.Path]::GetTempPath()) ('cloner-tests-' + [Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($results) | Out-Null
dotnet test $tests -c Release -f net48 --no-build --no-restore --logger 'trx;LogFileName=net48.trx' --results-directory $results
if ($LASTEXITCODE -ne 0) { throw 'Test execution failed.' }
[xml]$trx = Get-Content -LiteralPath (Join-Path $results 'net48.trx') -Raw
$c = $trx.TestRun.ResultSummary.Counters
if ($null -eq $c -or [int]$c.total -le 0 -or [int]$c.executed -ne [int]$c.total -or [int]$c.passed -ne [int]$c.total) {
    throw 'Test results contain failures, skips, or no executed cases; inspect the TRX.'
}
```

AppVeyor actually restores with dotnet, builds the full Release solution, then invokes `Source\Tests\bin\Release\net48\Cloner.Tests.exe` directly. Preserve that runner; if Test Explorer/VSTest isn't available use the existing executable and inspect its real summary and exit code. Sonar builds with `GenerateResourceUsePreserializedResources=false`; don't confuse that with the normal release resource configuration.

## Optional portable verification
`dotnet test 'Source/Tests/Cloner.Tests.vbproj' -p:PortableTests=true -f net10.0 -c Release` with compatible SDK and Git available (local loopback integration only). Core and tests opt into net10; GUI stays net48. Do not build the full GUI on unsupported OS, generate replacement WinForms stubs, or silently change frameworks to claim Windows coverage. If restore cannot resolve net48 references on the host, report blocked verification or use authorized appropriate tooling. No stale --no-build after changed source.

## Reporting
Report actual target, command, native exit code, test total/passed/failed/skipped/not run; a zero exit with no cases is not success. Separate portable tests, net48 tests, native process cancellation/DPAPI, and real Windows UI verification. If tests legitimately skip, report partial verification rather than changing runner settings to hide them. Historical conversation mentions 67 passing portable cases in the final iteration; this is not a current run. Check warnings and test registration; do not claim successful activation of the skill without executing the agent.

- Browser workflow regression checks: direct Start with default selection; reopen a customized selection; search without changing checked entries; global bulk actions with search active; fork/archive overlap; cancel without applying changes; confirm zero items and verify Start is disabled; preserve same-account selection after editing options. Verify column sorting, date formatting, native size formatting and dark headers/title bars manually under Windows, without appearance-only test additions.
