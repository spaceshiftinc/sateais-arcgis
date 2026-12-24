# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and the project uses
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Planned maintenance is named, with when to come back. Submitting, the
  estimate, loading a result, Refresh and Test Connection say that SateAIs is
  under maintenance and roughly how long it lasts, instead of "temporarily
  unavailable". Submissions are not sent again on their own.

### Changed

- Python client: `Jobs.wait()` checks every 30 seconds by default instead of
  every 10. An interval passed by the caller is used as before.

### Fixed

- Jobs keep being tracked through planned maintenance. Checks that fail during
  it no longer count toward giving up, and the next check waits for the time
  the server gives.

## [0.1.0] - 2026-11-17

First public release.

### Added

- **ArcGIS Pro add-in** (`SateAIs.AddIn.esriAddinX`, ArcGIS Pro 3.3 or later).
  A SateAIs tab on the ribbon opens a panel where you choose a detection,
  draw the area on the map, check the estimated cost and coverage, and submit.
  The Jobs tab follows each job, and a completed result loads as map layers
  saved in the project's default geodatabase.
- Detections: ship, oil slick, new building, disappeared building and
  time-series change.
- The API key is kept in the Windows Credential Manager. The `SATEAIS_API_KEY`
  environment variable and the `sateais` CLI's credentials file also work.

[0.1.0]: https://github.com/spaceshiftinc/sateais-arcgis/releases/tag/v0.1.0
