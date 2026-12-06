---
name: github-repo-cloner
description: Maintain, review, refactor, test and document GitHub Repo Cloner, a VB.NET net48 WinForms batch cloner of public repositories. Use for GitHub REST discovery, repository metadata and selection, archive/fork filtering, clone modes, safe optional updates, staged Git clones, immediate cancellation, process ownership, DPAPI API tokens, dark controls, progress, xUnit v3, CI and release work. También para corregir errores, revisar código, modificar la interfaz y preparar entregas de este proyecto.
---

# GitHub Repo Cloner engineering workflow

## Mandatory preparation
- Read [coding standards](references/coding-standards.md) and [repository and standards](references/repository-and-standards.md) in full before editing. Inspect the actual supplied checkout and identify the affected contracts, call sites, project registrations and tests.
- Read [historical lessons and regressions](references/lessons-and-regressions.md) before proposing a fix or refactor. Historical evidence is not proof of current behavior; current code and explicit user requirements take precedence. Known risks are not invariants to preserve and do not authorize unrelated changes.
- Read each applicable domain reference and [testing and verification](references/testing-and-verification.md). For packaging, documentation, version or CI work, read [delivery and release](references/delivery-and-release.md).

## Domain references
- [Catalog and credentials](references/catalog-and-credentials.md): public REST catalog, rate limits, JSON, tokens and DPAPI.
- [Batch and filesystem integrity](references/batch-and-filesystem-integrity.md): validation, skips, staging, retry and progress counts.
- [Git processes and cancellation](references/git-processes-and-cancellation.md): process lifetime, native jobs, output and safe shutdown.
- [UI and controls](references/ui-and-controls.md): dark UI, designer, English culture, progress buffering, confirmation and accessibility.

## Non-negotiable contracts
- Public repositories only; all categories initially included by default. Fork and archive options belong in the repository browser, not the main form or advanced options. Never confuse API authentication with Git clone authentication. Keep operations sequential: no parallel clones or updates, mirror mode or full backup features.
- Existing destinations are untouched and skipped immediately by default. Confirm explicit Fetch or FastForward operations, verify repository identity and safe state, never force-reset, clean, replace or recursively delete an existing repository. Fast-forwards may apply upstream tracked-file removals. Only clean staging directories owned by the current operation.
- Preserve the current applied selection, including an explicit empty selection, individual outcomes, retry context and non-secret settings/profile persistence. Start cloning uses that selection directly; browsing is optional and must not show a prompt to switch between all repositories and the selection. Do not treat GitHub repository size as network transfer size or estimate unavailable exact totals.
- Cancellation must interrupt Git without waiting for the remaining transfer. Confirm user-initiated Cancel and window close with the standard warning Yes/No dialog, default No. Wait only for termination and cleanup; retain completed repositories.
- Keep API and subprocess retries bounded, respect service limits, and never leak credentials. No live user-account, real token, remote clone or destructive filesystem test without explicit authorization.
- Profiles are edited provisionally inside Batch options, committed only on OK; successful profile actions require discard confirmation on Cancel/Escape/X. Enable actions only when their input or selection is valid.
- Preserve WinForms UI-thread affinity, explicit per-container keyboard navigation, native editor and scrollbar interaction, readable action/search captions and informative error diagnostics. Keep implementation details and mutable visual choices out of permanent design contracts.
- Keep the UI responsive and retain the independent Core and xUnit v3 projects; do not introduce legacy APIs unsupported by net48 or remove active dependencies merely to simplify a sandbox build.

## Definition of done
- Review scope and impacted invariants; add or update targeted functional regression coverage without weakening existing tests. Check actual framework, build settings and project registrations. Check case-insensitive VB.NET declarations, XML documentation coverage and parameter names in modified production code. For UI work, inspect TabIndex/TabStop across the actual container hierarchy and verify Tab/Shift+Tab on Windows when available. Do not add appearance-only tests without explicit authorization.
- Follow the requested verification scope; report actual build/test outcomes, counts, skips and blocked checks. A portable execution is not native Windows verification. Never claim unexecuted tests passed.
- Preserve unrelated edits, source formatting, encoding, localization policy and user-owned designer files. Deliver only the requested changes. Use English for code, docs and commit drafts; communicate with the owner in Spanish unless asked otherwise.
