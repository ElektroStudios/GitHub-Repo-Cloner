# GitHub Repo Cloner Log 📋

## v1.1

### New features

- Browse and select individual repositories before cloning, with search by name, language or description and filters for forks and archived repositories.
- Choose between full, shallow and partial cloning, with configurable history depth for shallow clones.
- Optionally fetch remote changes or update existing repositories using fast-forward only, without discarding local changes. Existing destinations are skipped by default.
- View individual batch results, search by repository name and retry only failed repositories.
- Open repository pages on GitHub and their local folders directly from the repository lists.
- Save, load and manage reusable cloning profiles, and optionally restore the last configuration on startup.
- Select a custom Git executable instead of relying on automatic detection.
- Export the activity log and optionally receive a notification when a batch finishes.
- View elapsed time, total reported transfer size and average transfer speed.

### Improvements and fixes

- All public repositories are selected by default. Starting a batch uses the confirmed selection without additional prompts.
- Repository list columns support ascending and descending sorting, with natural text order, numeric sorting for sizes and star counts, and chronological sorting for dates.
- Repository sizes are displayed in appropriate units (KB, MB or GB), and last-push dates are displayed in local time.
- Improved repository list responsiveness, reduced flickering and prevented columns from being resized to zero width.
- Fixed cross-thread UI access when browsing repositories or running batches, and improved error messages.
- Profile changes are saved only when accepting the options dialog. Cancelling discards pending changes after confirmation.
- Profile actions are enabled only when applicable, and unavailable local folders cannot be opened.
- Improved keyboard navigation, button icons, dialog icons, input borders and overall visual consistency.
- Dark native scrollbars in the activity log and repository lists where supported by Windows.

## v1.0
Initial Release.