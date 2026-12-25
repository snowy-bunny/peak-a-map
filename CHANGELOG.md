# Changelog

## [1.3.2] - 2026-12-25

### Changed

- Swap to reading from a shortened data file due to map rotation changes.

## [1.3.1] - 2026-11-02

### Added

- Add option to play random map using the mode dropdown in the map select UI.

### Changed

- Reorganize maps in map select UI to be ordered horizontally rather than vertically.
- Update map select UI to be automatically scrolled to the selected map index when open.

## [1.3.0] - 2026-10-22

### Fixed

- Fix preloading that broke due to PEAK update.

### Changed

- Update data file for PEAK 3.0.0 map patch.
- Change minor map select UI elements to better match large number of maps.
- Swap to hardcoded data instead of data file to prevent slow loading from large number of maps.

## [1.2.12] - 2026-10-02

### Changed

- Update data file to support PEAK 2.6.a map patch.
- Update BepInEx dependency to version 5.4.75301.

## [1.2.11] - 2026-09-28

### Changed

- Update data file to support PEAK 2.5.a map patch.

### Fixed

- Fix bug where incorrect daily map was selected while playing offline after running a custom map.

## [1.2.10] - 2026-09-02

### Changed

- Update data file to support PEAK 2.4.a map patch.

## [1.2.9] - 2026-08-27

### Changed

- Update data file to support PEAK 2.3.a map patch.

## [1.2.8] - 2026-08-18

### Changed

- Update data file to support PEAK 2.2.a map patch.

## [1.2.7] - 2026-08-13

### Fixed

- Fix bug that changed title screen dev message after leaving a custom map run.

### Changed

- Update data file to support PEAK 2.1.a map patch.

## [1.2.6] - 2026-08-11

### Fixed

- Add appropriate names & localization for Gloom and The Citadel in map select UI and biomes text in HUD.

### Changed

- Update data file to support PEAK 2.0.a map patch.

## [1.2.5] - 2026-07-23

### Changed

- Update data file to support PEAK 1.65.a map patch.
- Change preloading to only be necessary for detecting when Tomb is open and the data file is incomplete.
- Update map select UI to display variants even when the data file is incomplete.

## [1.2.4] - 2026-06-24

### Changed

- Update data file to support PEAK 1.64.a map patch.

## [1.2.3] - 2026-06-09

### Changed

- Update data file to support PEAK 1.63.a map patch.

## [1.2.2] - 2026-05-16

### Fixed

- Replace placeholders in Thunderstore page "Details" and "Changelog".

## [1.2.1] - 2026-05-12

### Changed

- Update data file to support PEAK 1.62.a map patch.

## [1.2.0] - 2026-04-22

### Added

- Add popup option to choose whether or not to preload missing data instead of automatically preloading.
- Display biomes in map select UI even when data file is missing info.

### Changed

- Change button text in preloading screen from "QUIT" to "CANCEL".

### Fixed

- Fix data file for PEAK 1.61.a map patch.
- Fix bug where preloading sometimes didn't find the biome variant.

## [1.1.3] - 2026-04-13

### Changed

- Update data file to support PEAK 1.61.a map patch.

## [1.1.2] - 2026-04-09

### Added

- Add scrollbar to map select UI when there are more maps than can be visible.

## [1.1.1] - 2026-04-08

### Changed

- Update Thunderstore description.

## [1.1.0] - 2026-04-08

### Added

- Add biome variant and open tomb information to the in-game map select UI.
- Add ability to enable/disable the biomes text in HUD from the map select UI.

### Changed

- Move map select UI to its own menu that can be opened from the boarding pass.

### Fixed

- Fix color and ordering issues with the map select UI that would occur with certain total amounts of maps.

## [1.0.3] - 2026-04-01

### Added

- Prevent preloading from happening when a new PEAK patch doesn't change the map rotation.

## [1.0.2] - 2026-04-01

### Changed

- Update data file to support PEAK 1.60.c.

## [1.0.1] - 2026-03-30

### Changed

- Update data file to support PEAK 1.60.b.

### Fixed

- Reduce chances of crashing while preloading many levels.
- Center biomes text in HUD to fix overlapping during a custom run.

## [1.0.0] - 2026-03-03

_First release_
