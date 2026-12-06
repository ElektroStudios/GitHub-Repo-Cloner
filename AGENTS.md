# GitHub Repo Cloner

## Mandatory project skill
Use `github-repo-cloner` for all work on this repository: implementation, review, bug fixes, refactoring, tests, documentation, build and release preparation.

Select exactly one local copy, using the native skill mechanism where available:
- OpenAI Codex and compatible agents: `.agents/skills/github-repo-cloner/SKILL.md`.
- Claude Code: `.claude/skills/github-repo-cloner/SKILL.md`.
- Other agents: prefer their supported discovery mechanism; otherwise use the `.agents/skills/` copy.

If the preferred copy is unavailable, the identical technical alternative may be used. Do not combine copies. Resolve references relative to the selected skill's directory. If no copy is accessible, report that limitation rather than inventing instructions.

## Non-negotiable requirements
- Read the complete coding standards, repository reference, historical lessons and task-relevant references before modifying code; follow the skill's Definition of Done. Current source/configuration and explicit user constraints take precedence over historical transcripts.
- Public repositories only; all public repositories are selected initially, including forks and archives unless saved category preferences exclude them. Category options belong in the repository browser. Keep all clone and update operations sequential; no parallelism, mirror or full GitHub backup. Skip existing destinations by default. Fetch and fast-forward are explicit, confirmed alternatives for verified matching working copies. Never force-reset, clean, replace or recursively delete an existing repository. Clone into owned staging and publish without overwrite.
- Start cloning always uses the current selection; an empty selection must never imply all repositories, and browsing is optional. Explicit selections and retries must use their own immutable repository set and original account/destination/options, not silently rediscover or switch to all repositories. Keep individual terminal outcomes. Store profiles/settings separately from credentials; never persist the API token in profiles or logs.
- User-confirmed Cancel and X interrupt Git immediately, then wait only for owned process termination and cleanup; retain completed clones. Standard Warning Yes/No MessageBox, default No. No blocking UI, silent cancellation or waiting for the remaining download.
- In Batch options, Load edits an independent working copy; Save/Delete stage changes in memory. Persist profiles only after OK, discard edits on Cancel/Escape/X, and warn after successful profile actions (Yes/No, default No). Load/Delete require an existing case-insensitive profile name; Save requires a valid name. Do not silently write settings while a cancellable dialog is open.
- WinForms continuations that access controls retain the UI context (`ConfigureAwait(True)` or explicit marshaling); Core and non-UI awaits use `ConfigureAwait(False)`. Surface real UI operation failures, including underlying invocation exceptions, without exposing credentials or hiding unexpected nulls.
- Maintain predictable Tab/Shift+Tab navigation by container; configuration before execution, explicit sibling indices, no focus on decorative frames, and accessible native editor/scrollbar behavior. Match the existing visual language, avoid flicker, and do not freeze mutable design properties or add appearance-only tests unless requested.
- Complete English XML documentation for all hand-written production members, including private members and applicable parameters, returns, values and exceptions; separate documentation blocks with a blank source line. VB.NET identifiers are case-insensitive: backing fields must have distinct names. Do not rewrite generated files or expand a production-only documentation task into Tests.
- Optional API token uses CurrentUser DPAPI, separate from Git cloning. Never expose real credentials. Use simulated HTTP, temporary folders, isolated registry keys and only owned local subprocesses for tests.
- Preserve VB.NET net48 GUI/Core and xUnit v3 tests, optional portable net10 test configuration, actual dependencies and project registrations. Don't remove System.Resources.Extensions or alter resource settings because a different repository did so.
- Preserve all unrelated changes; follow explicit static-only requests. Never commit, push, publish or release without explicit authorization. Report actual build/test results and separate portable from native Windows verification.
- Keep both technical skill copies byte-identical whenever updating either one. NOTES.md is private local context, not technical guidance: never load its private conversations without explicit authorization, copy it across agents, stage it, or include it in public delivery. Do not modify .gitignore to enforce this.
