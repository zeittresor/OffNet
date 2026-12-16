# Changelog

## 1.7.8

- Align the tray menu traffic and hardware panels to one common 430 px width, with shared title insets, borders and symmetric host spacing.
- Enable CPU, GPU, RAM and VRAM by default in new settings and Restore Defaults to match the supplied screenshot. Retain the stacked layout, 370 px width, four traffic streams, existing themes, fixed 120 Mbit/s scale and 5% color steps. Free-space monitoring stays opt-in. Explicit saved settings are unchanged.
- Extend regression checks for the default profile and shared popup geometry.

## 1.7.7

- Stack traffic and hardware using one common font and four paired columns, with shared origins and consistent marker slots. Missing metrics do not shift the paired values; optional drives use additional columns.
- Add persisted hardware-left checkbox for side-by-side mode (default: traffic left). Expand scrollable options layout and update EN/DE/FR labels.
- Add regression checks for paired column mapping, disabled values and inline ordering.

## 1.7.6

- Added persisted CPU/GPU/RAM/VRAM indicator color resolution selector (10%, 5%, 2%, 1%, 0.1%); default and Restore Defaults use 5%.
- Use one lazily generated, cached palette shared by taskbar and tray menu; reuse colors on subsequent renders and rebuild on resolution change. Numerical telemetry and sample rates are unchanged.
- Added EN/DE/FR label, scrollable dialog space, and regression coverage for every resolution and invalid configuration.

## 1.7.5

- Fixed the inline taskbar layout: the saved hardware-beside-traffic option now controls the layout directly, instead of being silently overridden by a 7.5-point equal-width fit check.
- Inline mode automatically increases the requested width as necessary (capped at 720 px and available taskbar space) and allocates cells proportionally to their actual measured text. The graph/scale remains separate; stacked layout and the utilization gradient are unchanged.
- Added regression checks for layout selection and cell allocation at narrow and wide sizes.

## 1.7.4

- Replace four abrupt utilization color thresholds with a continuous RGB gradient for CPU, GPU, RAM and VRAM in both views. Preserve the 10/40/70/95% color reference points, interpolate between them, clamp out-of-range values and retain gray for unavailable data.
- Extend regression checks to cover exact anchors, intermediate colors, invalid input and continuity. All other behavior and settings remain unchanged.

## 1.7.3

- Renamed the purple stream to Other network adapters and record it in both online and offline states, including scale and both displays. Prefer managed adapter GUID matches; description fallback only for devices without a GUID.
- Separate persisted curve switches for every traffic stream; keep numeric readouts and scale participation independent. Larger text-only presentation when all curves are disabled.
- Added persisted inline hardware layout, width-aware fallback to stacked rows, clipped independent graph/scale/value bands and colored CPU/GPU/RAM/VRAM utilization markers.
- Corrected shutdown/logoff close handling (only normal user close hides the main window); stop timers, guard late reconnect callbacks and release resources independently.
- Reset stale traffic baselines, discard failed/down-interface counters, preserve the latest value in dynamic scaling when sample intervals exceed refresh intervals, reject non-finite fixed scale settings.
- Updated English, German and French UI strings, version metadata and documentation. Added optional Windows regression checks.

## 1.7.2

- Updated fresh-install / Restore-defaults values to match the supplied screenshots.
- Default application theme: **Ocean**; statistics theme: **Hellfire**.
- Traffic tray overview and permanent taskbar meter are enabled by default.
- Default taskbar font: **Tahoma**; text shadow enabled; shadow color **#400040**; width **370 px**.
- Default history: **1 minute**, **96 measurement points**, fixed **120 Mbit/s** scale, dynamic refresh value **1 second**.
- Download and Upload affect the scale by default; Offline network activity and Disk activity do not.
- Default disk activity color changed to **#006C00**.
- Added configurable **System telemetry text color**.
- CPU/GPU/RAM/VRAM are centered and distributed evenly across the available statistics width.
- Permanent taskbar system telemetry items are distributed symmetrically instead of being left-aligned.
- Free-space warning checkboxes remain readable/configurable even when the free-space slot is disabled.

## 1.7.1

- Fixed the 1.7.0 build failure caused by a duplicated `internal struct DISK_PERFORMANCE` declaration.
- Resolves compiler errors CS1514, CS1513 and CS0102 around `OffNet.cs` line 988.
- Reviewed all declared classes/structs for accidental duplicate type declarations; no other duplicate type was found.
- Preserved all 1.7.0 CPU/GPU/RAM/VRAM/free-space telemetry features unchanged.

## 1.7.0

- Added optional **CPU usage (%)** telemetry; disabled by default.
- Added optional **GPU usage (%)** telemetry; disabled by default.
- Added optional **RAM usage (%)** telemetry; disabled by default.
- Added optional **VRAM usage (%)** telemetry; disabled by default.
- Added up to **three configurable free-space readouts**.
- Free-space units can independently be selected as **MiB, GiB or TiB**.
- Added per-drive optional low-free-space warnings with configurable thresholds.
- Low-space warnings are edge-triggered: one warning when a drive crosses below its limit, then re-armed only after recovery.
- Added a separate lightweight 2-second system-telemetry timer so these values do not inherit high-frequency traffic sampling.
- Added a dedicated system-telemetry section in the tray statistics popup.
- Added a compact system-status line to the permanent taskbar meter when system telemetry is enabled.
- System telemetry does **not** influence the network/storage-throughput Y-axis.
- GPU/VRAM telemetry uses Windows GPU performance counters and reports `N/A` if unavailable.
- System telemetry pauses during true full-screen applications together with traffic monitoring.
- All new telemetry remains disabled by default.

## 1.6.2

- Added an optional safety confirmation for PnP network-device Activate/Disable actions.
- Confirmation is enabled by default and can be disabled in **Options** for immediate switching without another popup.
- The confirmation setting applies to both the main OffNet window and tray Activate/Disable actions.
- Added **Dynamic Y-axis scaling** on/off control.
- Added a manually configurable **Fixed Y-axis maximum (Mbit/s)**.
- In fixed-scale mode, values above the configured maximum remain numerically correct but their graph curve is clipped at the top edge.
- Fixed-scale mode applies to both the tray-menu graph and permanent taskbar meter.
- Dynamic scale refresh and per-stream `Affects scale` controls are disabled in Options while fixed-scale mode is selected.
- Preserved all OffNet 1.6.1 stream visibility, scale-influence, taskbar width, text-shadow, disk activity, full-screen and theme features.

## 1.6.1

- Added independent **Show** and **Affects scale** controls for Download, Upload, Offline network activity and Disk activity.
- Disk activity remains visible by default but no longer affects automatic graph scaling by default.
- Added a configurable permanent taskbar-meter width slider (**260–720 px**, default **420 px**).
- Taskbar width is still clamped to the actual free area before the Windows notification section.
- Fixed the taskbar text-shadow option so one common shadow color is applied consistently to every visible stream value and the scale label.
- Added a configurable taskbar shadow color; default is black.
- Preserved all OffNet 1.6.0 network/device, disk-monitoring, theme, full-screen and traffic-history features.

## 1.6.0

- Added a fourth telemetry stream: **Disk activity** in Mbit/s.
- Disk activity represents combined local physical-disk read + write throughput.
- Added independent visibility check boxes for Download, Upload, Offline network activity and Disk activity.
- Enabling all four check boxes displays all available streams.
- Added a configurable disk-activity curve/value color.
- The tray-menu graph and permanent taskbar meter both honor the same stream-visibility selection.
- Automatic Y-axis scaling now considers only streams that are currently visible.
- Hidden disk telemetry is not queried, reducing unnecessary work when the disk stream is disabled.
- Disk telemetry uses language-independent Windows `IOCTL_DISK_PERFORMANCE` counters rather than WMI, PowerShell or localized Performance Counter names.
- The taskbar meter dynamically distributes its value cells across the selected streams and widens when four streams are visible.
- The tray-menu graph uses one or two legend rows depending on the selected stream count.
- Preserved the 1.5.2 fine-grained adaptive scale, full-screen pausing, themes, taskbar font/shadow settings and PnP device controls.

## 1.5.2

- Refined the adaptive traffic graph Y-axis scaling.
- Replaced the coarse 1 / 1.5 / 2 / 3 / 5 / 7.5 / 10 scale ladder with finer decimal subdivisions.
- A recent peak around 99 Mbit/s now produces roughly a 110 Mbit/s ceiling instead of 150 Mbit/s.
- Keeps the existing ~10% visual headroom and configurable scale-refresh interval.
- Applies to both the tray-menu graph and the permanent taskbar meter through the shared `TrafficScaleState`.

## 1.5.1

- Added explicit Windows executable version metadata.
- `OffNet.exe` now reports file version **1.5.1.0** and product version **1.5.1** instead of `0.0.0.0`.
- Added descriptive file/product metadata for Windows Explorer's **Details** tab.
- Embedded `zeittresor` as the company/project owner.
- Embedded the MIT license/copyright reference.
- Embedded the project/source reference `https://github.com/zeittresor/OffNet` in assembly metadata.
- Added `AssemblyInfo.cs` to keep executable metadata separate and maintainable.
- The OffNet main window and Options dialog now display the same icon embedded in `OffNet.exe`.
- Preserved all OffNet 1.5.0 traffic, full-screen, theme, tray and device-control features.

## 1.5.0

- Added dynamic throughput-scale recalculation, defaulting to **5 seconds**.
- Added a **1–30 second** scale-update slider in Traffic options.
- Both the tray-menu graph and permanent taskbar meter now use recent traffic for adaptive Y-axis scaling, so low current throughput remains visually meaningful after old high peaks.
- Added true foreground full-screen detection.
- While a game, browser or other application occupies its monitor in full-screen mode, OffNet hides the taskbar meter and pauses traffic sampling for both graph views.
- Traffic monitoring resumes automatically after full-screen mode ends, with byte counters re-baselined to avoid false spikes.
- Added application-wide themes: **Muffin, Light, Dark, Sepia, Ocean, Matrix, Hellfire, Purple, Aurora**.
- **Muffin** represents the original neutral/light OffNet appearance.
- Added contrast-aware theme colors for backgrounds, controls, inputs, grids, menus, selections and status text.
- Added a custom themed tray-menu renderer for readable selections in dark/custom themes.
- Increased the Options dialog's usable vertical size while retaining automatic scrollbars and a 50-pixel top/bottom working-area safety margin.
- Permanent taskbar rates now use **two decimal places** (`1.23 Mbit`).
- Added an all-or-none **Text shadow in taskbar meter** option directly below the font selector; default is **off**.
- Preserved 1-minute / 75-point traffic defaults, 10-second to 10-minute history slider, 10–300 measurement points, taskbar font selection and single status icon.

## 1.4.0

- Changed the default traffic history to **1 minute**.
- Changed the default measurement resolution to **75 points**.
- Replaced the old minute field with a slider from **10 seconds to 10 minutes** in **10-second steps**.
- Reduced the measurement-point range to **10–300 points**.
- Sampling frequency is calculated from the selected history window and measurement-point count.
- Added statistics themes: **Light, Dark, Sepia, Ocean, Matrix, Hellfire, Purple, Aurora**.
- Themes style graph background/grid/borders/supporting text without overriding the three configurable traffic-curve colors.
- Preserved the transparent permanent taskbar meter, selectable taskbar font, Z-order fix, scrollable Options dialog, and single OffNet status icon.

## 1.3.2

- Added a **Measurement points** slider to Traffic options.
- Configurable range: **10–1000 points**; default: **600**.
- The requested points are distributed across the complete selected rolling history rather than simply truncating one-second samples.
- Traffic sampling interval is now calculated dynamically from history duration / measurement-point count.
- The traffic history is capped to the selected number of points as well as the selected time window.
- Sparse configurations such as 60 minutes / 10 points are handled correctly instead of being discarded as stale counter intervals.
- Preserved the 1.3.1 taskbar Z-order fix, selectable taskbar font, scrollable Options dialog, and all three traffic streams.

## 1.3.1

- Fixed the permanent taskbar throughput meter being visually pushed behind the Windows taskbar after focus changes.
- Added explicit `SetWindowPos(... HWND_TOPMOST ... SWP_NOACTIVATE ...)` Z-order maintenance.
- Kept the taskbar meter click-through and non-activating.
- Increased taskbar-meter readability with a horizontal current-value layout.
- Added a selectable taskbar-meter font in **Options**.
- Default taskbar-meter font is **Segoe UI Semibold**.
- Added safe font fallback if a configured font is unavailable.
- Made the Options dialog resizable and automatically scrollable when its content no longer fits.
- Preserved the transparent taskbar background, three traffic streams, configurable traffic colors/history, runtime languages, and the 1.2.1 startup-setting isolation fix.

## 1.3.0

- Added an optional permanent network-throughput meter for the Windows taskbar.
- Added **Show permanent throughput meter on the Windows taskbar** to **Options**.
- The taskbar meter uses the same configurable 1–60 minute rolling history as the tray-menu graph (10 minutes by default).
- Displays current **Download**, **Upload**, and **Offline activity** values in Mbit/s.
- Draws all three traffic curves in one compact graph using the configured traffic colors.
- The graph Y scale automatically moves upward or downward according to the highest visible throughput in the selected rolling history window.
- Offline activity remains a separate third stream and is only plotted for periods in which all OffNet-managed adapters are disabled.
- The taskbar meter background is transparent so the real Windows taskbar theme/accent/transparency remains visible.
- The meter is click-through, does not take keyboard focus, and does not block taskbar mouse interaction.
- Added a compact current-state circle to the taskbar meter.
- Traffic sampling now remains active when either the tray-menu graph or taskbar meter is enabled; sampling remains dormant when both are disabled.
- Preserved the 1.2.1 runtime-language/autostart decoupling fix.

## 1.2.1

- Fixed runtime language/options changes being coupled to Windows autostart registration.
- Windows Task Scheduler is now touched only when the autostart checkbox actually changes.
- Normal options are saved and applied before any optional autostart operation.
- Made scheduled-task executable path handling more robust and removed the unnecessary working-directory field.
- Ensured the Options OK button commits values before the dialog closes.


## 1.2.0

- Added an optional rolling network-throughput overview directly inside the tray context menu.
- Default graph history is 10 minutes and can be configured from 1 to 60 minutes in **Options**.
- Added overlapping **Download** and **Upload** curves in Mbit/s.
- Added a third **Offline activity** curve. It is visible only for periods in which all OffNet-managed adapters are disabled and reports combined RX + TX traffic on other active adapters.
- Added configurable colors for all three traffic curves.
- Traffic sampling continues while the tray menu is closed when the overview option is enabled, preserving the rolling history.
- Traffic sampling is disabled entirely when the overview option is off to keep background overhead minimal.
- Left and right tray-icon clicks now use the same popup path.
- Explicitly enabled normal context-menu AutoClose behavior so clicking outside the tray popup closes it immediately.
- Kept the tray action list compact; the graph is optional and appears above the existing actions.
- Added English, German and French localization for the new traffic options and graph labels.

## 1.1.2

- Added an **Options** checkbox to start OffNet automatically at Windows sign-in.
- Autostart uses Windows Task Scheduler with a per-user **At log on** trigger and **highest privileges**, avoiding the limitations of ordinary startup entries for elevated applications.
- Disabling the checkbox removes the scheduled task.
- Saving Options while autostart is enabled refreshes the task to the current `OffNet.exe` path.
- Added English, German and French localization for the new option and related errors.

## 1.1.1

- Simplified the tray context menu.
- Removed the direct GitHub project entry from the tray menu.
- Removed the direct Windows Device Manager entry from the tray menu.
- The GitHub project link remains available in **Options**.
- Windows Device Manager remains available from the main OffNet window.
- Kept the tray focused on core actions: Activate, Disable, Reconnect, Open OffNet, Options, Exit.

## 1.1.0

- English is now the default UI language.
- Added runtime language selection: English, German and French.
- Added a tray **Options** item and Options dialog.
- Added configurable tray colors for active/Internet, disabled and active/no-Internet states.
- Added a direct link to https://github.com/zeittresor/OffNet in the tray menu and Options dialog.
- Added English GitHub-ready `README.md`.
- Preserved lightweight C# / WinForms architecture, native PnP device control and MIT licensing.
- Kept the 1.0.1 device-list layout fix and hardware-first sorting.
