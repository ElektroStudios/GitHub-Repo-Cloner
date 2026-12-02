# Repository and engineering standards

## Baseline and authority
- Repository: https://github.com/ElektroStudios/GitHub-Repo-Cloner. Inspected main at `47f6f7381619ee161d82e57bd7d2fc3a1abd1772`; 13 commit messages including bodies, through the initial commit. The current changelog is `v1.0`, Initial Release; assembly and manifest version 1.0.0.0. The extensive design history is in the supplied conversation, not detailed Git commit bodies. Treat the current checkout as authoritative for later tasks.
- `Source/GitHub Repo Cloner.slnx` contains exactly these three projects at the inspected revision:
  - `Source/GitHub Repo Cloner/GitHub Repo Cloner.vbproj`: classic VB WinExe, net48, AnyCPU, Prefer32Bit false, VB application framework, explicit Compile/EmbeddedResource includes.
  - `Source/Core/Cloner.Core.vbproj`: SDK-style library, net48, namespace `GitHub_Repo_Cloner.Core`, InternalsVisibleTo `Cloner.Tests`.
  - `Source/Tests/Cloner.Tests.vbproj`: SDK-style test executable, net48, xUnit v3 4.0.3, xunit.runner.visualstudio 4.0.1, Microsoft.NET.Test.Sdk 18.12.0. Both Core and Tests additionally target net10.0 only when `PortableTests=true`.
- All three projects use Option Strict On, Explicit On, Infer Off. Source encoding is mixed: at this revision all 25 VB files are CRLF; nine have UTF-8 BOM. Preserve existing bytes and match neighboring files for additions; do not mass-normalize to the general BOM default.
- The GUI uses Ookii.Dialogs.WinForms 4.0.0 and System.Resources.Extensions 11.0.0 via PackageReference. No packages.config. Its own GenerateResourceUsePreserializedResources is true; Sonar explicitly passes false. AppVeyor uses the project default. Do not remove the package or globally change the resource property based on other repositories. Core uses framework System.Net.Http and System.Runtime.Serialization on net48; catalog JSON uses DataContractJsonSerializer, not System.Text.Json.
- `Source/Windows/` contains prebuilt distribution files; do not treat these as source or proof of a new build. `README.md` documents the current public-only scope and optional token; `Docs/CHANGELOG.md` tracks releases.

## Responsibilities
- `Core/CloneContracts.vb`: options, owner validation, repository and progress models, IRepositoryCatalog and IGitClient, BatchMessageKind, GitCommandException.
- `Core/GitHubCatalog.vb`: REST listing, deduplication, pagination and bounded HTTP retries. `CloneBatch.vb`: sequential orchestration, safe destinations and outcome reporting; neither should reference WinForms.
- `Core/GitClient.vb`: Git discovery, arguments, process management; `GitProgressParser.vb`: progress format; `WindowsProcessJob.vb`: NETFRAMEWORK native process job lifetime.
- GUI `UI/Form1.vb`: lifecycle and dashboard; `UI/ProgressBuffer.vb`, `ProgressTrack.vb`, `IconButton.vb`, `ForkCheckBox.vb`, `TokenDialog.vb` are distinct responsibilities; `Services/TokenStore.vb` owns persistence. `My Project/ApplicationEvents.vb` sets culture before the form is created.
- Do not collapse these responsibilities into the form or require the full GUI to unit-test business logic. Preserve test seams, including injected catalog/Git implementations, delay, clock and HTTP handler.
- Do not replace Ookii, migrate the classic GUI project, force an x64-only app, or add modern-only APIs to net48 for verification convenience. Keep source/project and generated resources synchronized if explicitly changing them.
