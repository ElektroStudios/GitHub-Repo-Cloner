# GitHub Repo Cloner Log 📋

## v1.1

- Browse, filter and select public repositories before cloning; inspect repository metadata and local availability.
- Select all public repositories by default, with fork and archive options in the repository browser.
- Preserve the applied selection when starting a batch; allow an empty selection and remove the extra selection confirmation prompt.
- Add Windows natural text sorting, chronological and numeric sorting, readable dates and native size formatting.
- Match the original UI palette and explain Full, Shallow and Partial clone modes and existing-repository policies.
- Optionally fetch or fast-forward verified existing working copies. Skip remains the default.
- View individual results, retry only failed repositories and open local folders or GitHub pages.
- Save named profiles and remember the last configuration; choose a custom Git executable.
- Export the activity log, display elapsed time and reported transfer statistics, and optionally notify when finished.
- Keep all cloning and update operations sequential.
- Improve ListView rendering and reduce flicker, enforce minimum column widths, and position sorting indicators at the right edge of headers.
- Clarify repository search fields and selection status, delimit main-window panels, and explain unavailable local folders while disabling their open action.
- Preserve the WinForms synchronization context when browsing repositories or running batches; report underlying invocation exceptions in explicit error dialogs.
- Match NumericUpDown and ComboBox borders to the existing input style, including corrected ComboBox bottom-edge clipping and layout updates.
- Clarify how to enter or select a profile name; enable Save only for valid names and Load and Delete only for existing profiles.
- Validate profile existence before confirmation, identify the profile in replacement and deletion prompts, and refresh the available actions after saving or deleting.
- Stage profile loads, saves and deletions in the batch options dialog; persist changes only on OK and warn before discarding pending changes on Cancel, Escape or window close.
- Add descriptive monochrome action icons to buttons across the main window and dialogs, with DPI-aware image handling and the shared application window icon.
- Correct keyboard tab order across the main window and dialogs, including nested input frames, so configuration precedes batch execution and decorative containers do not take focus.
- Rename the Activity caption to Activity Log and request native dark scrollbar styling for the activity log and repository lists where supported by Windows, retaining normal scrollbar and thumb behavior.
- Complete English XML documentation for hand-written WinForms and Core members, including private members, parameters, return values, property values and applicable exceptions; improve documentation spacing.
- Add regression tests for archive filters, individual outcomes, clone options, transfer statistics, profile name validation and staged profile editing.

## v1.0
Initial Release.
