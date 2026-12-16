# OffNet 1.7.8

OffNet is a lightweight Windows 10/11 tray application for enabling and disabling network devices directly at the Windows **PnP/driver level**.

<img width="621" height="471" alt="offnet178" src="https://github.com/user-attachments/assets/f1ab8cd6-4e14-496e-aacf-2eb85e4e741b" />

Project page: **https://github.com/zeittresor/OffNet**

## Features

- Small C# / WinForms application; no Electron or browser runtime.
- Uses Windows SetupAPI / Configuration Manager APIs for network-device control.
- Persistent device disable through `CM_Disable_DevNode(..., CM_DISABLE_PERSIST)`.
- Tray status indicator:
  - **Green by default:** at least one managed device is enabled and Windows reports Internet access.
  - **Red by default:** managed devices are disabled at PnP/driver level.
  - **Blinking yellow by default:** a managed device is enabled, but Windows reports no Internet access.
- Tray actions: **Activate**, **Disable**, and **Reconnect**.
- Reconnect runs DHCP release/renew for IPv4 and IPv6 without showing a console window.
- Per-device **Tray control** selection so physical adapters can be managed without disabling every WAN miniport or virtual adapter.
- Optional rolling traffic graph directly inside the tray menu.
- Optional permanent, click-through throughput meter visually embedded in the Windows taskbar.
- UI languages: **English (default)**, **German**, and **French**.
- Configurable tray-state colors and traffic-graph colors.
- Optional automatic startup at Windows sign-in.
- Project link available from the Options dialog.
- No telemetry and no cloud dependency.
- MIT licensed.

## Why PnP-level disabling?

OffNet does not merely disconnect a network profile or disable a logical interface. The `Disable` action disables the selected Windows PnP device node itself. This is comparable to disabling a device in Device Manager and remains disabled across reboot when the Windows API accepts `CM_DISABLE_PERSIST` for the device.

Software running with ordinary user privileges cannot simply re-enable such a device through normal network-interface APIs. Software running with administrator or SYSTEM privileges can still re-enable Windows PnP devices; OffNet is not intended to override Windows administrator authority.

## Tray menu

A **left or right click** on the tray circle opens the same deliberately compact context menu:

- Activate
- Disable
- Reconnect
- Open OffNet...
- Options...
- Exit

If the optional traffic overview is enabled, its graph is shown above these actions.

The context menu uses normal Windows popup behavior: clicking anywhere outside it closes the menu immediately.

The project link is intentionally kept inside **Options** rather than the tray menu. Windows Device Manager remains accessible from the main OffNet window.

## Optional traffic overview

The tray menu can display a continuously updated rolling traffic graph.

Default history length: **1 minute**

The history length is configurable in **Options** with a slider from **10 seconds to 10 minutes** in **10-second steps**.

Four independently colored streams are available:

- **Download** — receive throughput on OffNet-managed network adapters, in Mbit/s.
- **Upload** — send throughput on OffNet-managed network adapters, in Mbit/s.
- **Other network adapters** — combined receive + send throughput on all active unmanaged adapters, online and offline. This includes virtual adapters that are not selected for OffNet control.
- **Disk activity** — combined read + write throughput of local physical disks, in Mbit/s.

All enabled streams share the same graph and can overlap. Their separate colors make them distinguishable. Each stream can be independently shown or hidden in **Options**.

The purple curve remains active in every network state so traffic on unmanaged adapters can be noticed even when the controlled adapters are disabled. The first checkbox controls stream collection and numeric visibility; the Curve checkbox controls its line independently. Affects scale controls dynamic scaling, even when only the numeric value is shown. Disabling the stream itself excludes it from scaling and skips disk queries if disk activity is disabled.

Traffic sampling is derived from the selected history window and measurement-point count. The current default is **1 minute / 96 points**, or roughly one sample every **0.625 seconds**.

No external server is contacted for the statistics. OffNet reads local Windows network-interface byte counters and, when enabled, local physical-disk performance counters through the Windows disk driver.

## Options

The **Options** dialog allows you to change:

- Language: English / German / French
- Active + Internet tray-circle color
- Disabled tray-circle color
- Active but no Internet tray-circle color
- Show or hide the traffic overview in the tray menu
- Show or hide the permanent taskbar throughput meter
- Traffic history window (10 seconds to 10 minutes)
- Measurement points (10 to 300)
- Show/hide Download, Upload, Other network adapters, and Disk activity independently; toggle each curve separately
- Download curve color
- Upload curve color
- Offline-network-activity curve color
- Disk-activity curve color
- Start OffNet automatically when you sign in to Windows
- Open the OffNet project page on GitHub

The no-Internet tray state blinks between the chosen color and a lighter version of the same color.

Settings are stored in:

```text
%LOCALAPPDATA%\OffNet\settings.ini
```

Managed device instance IDs are stored separately in:

```text
%LOCALAPPDATA%\OffNet\managed_devices.txt
```

## Automatic startup

Because OffNet needs elevated privileges for PnP/driver-level device control, the automatic-start option does **not** use the ordinary Startup folder or `HKCU\...\Run` registry value. Instead, OffNet registers a per-user Windows Task Scheduler task with an **At log on** trigger and **highest privileges**. Disabling the checkbox removes that task.

The task points to the current `OffNet.exe`. OffNet only changes the scheduled task when the automatic-start checkbox itself is changed. If the application is moved to another folder, disable and re-enable the automatic-start option once so the task is registered with the new executable path.

## Build

OffNet is intentionally kept simple and runtime-light. On a Windows machine, run:

```text
Build_OffNet.cmd
```

The script looks for the classic .NET Framework C# compiler (`csc.exe`) and creates:

```text
OffNet.exe
```

You can also run:

```text
Start_OffNet.cmd
```

If the EXE does not exist yet, the script builds it first and then starts it.

The generated EXE includes a manifest that requests administrator privileges because PnP device state changes require elevation.

## Reconnect behavior

Reconnect executes the equivalent of:

```text
ipconfig /release *
ipconfig /release6 *
ipconfig /renew *
ipconfig /renew6 *
```

Statically configured addresses are not converted to DHCP addresses by OffNet.

## Remote-session warning

Disabling the physical network adapter currently carrying an RDP, VPN, TeamViewer, AnyDesk, or other remote session can disconnect that session immediately. OffNet asks for confirmation before disabling managed devices.

## License

OffNet is released under the **MIT License**. See [LICENSE](LICENSE).


## Runtime options reliability (1.2.1)

- Language, tray colors, traffic history and graph options are applied independently from Windows autostart.
- The Task Scheduler entry is modified only when the **Start OffNet automatically when I sign in to Windows** checkbox actually changes.
- A Windows autostart error therefore no longer prevents a runtime language change or any other OffNet option from being saved.
- Scheduled-task registration now uses the running executable's resolved path and no unnecessary working-directory field.


## Permanent taskbar throughput meter

OffNet can optionally show a lightweight, click-through throughput meter directly over the Windows taskbar. It shares the same rolling history and colors as the tray-menu graph and displays Download, Upload, and Offline activity in Mbit/s. The graph scale follows the highest visible value in the selected rolling time window and can move both upward and downward as old peaks leave the history.

The meter background is transparent, so the current Windows taskbar appearance remains visible underneath it.


## Taskbar meter readability and Z-order (historical 1.3.1 notes)

Version 1.3.1 improves the optional permanent Windows-taskbar throughput meter:

- OffNet explicitly reapplies the Win32 topmost Z-order while the meter is visible using `SetWindowPos(..., HWND_TOPMOST, ... SWP_NOACTIVATE ...)`.
- The meter remains click-through and does not take keyboard focus.
- Z-order and position are refreshed periodically while the meter is enabled, preventing the taskbar compositor from visually covering it after focus changes.
- Current Download, Upload and Offline-activity values are arranged horizontally instead of being squeezed into three vertical rows.
- The taskbar meter font is selectable in **Options** from the fonts installed on Windows.
- Original 1.3.1 default meter font: **Segoe UI Semibold** (current default: Tahoma).
- If a configured font is unavailable, OffNet falls back safely to Segoe UI Semibold / Segoe UI.
- The Options dialog is resizable and scrollable so future options remain accessible on smaller displays.


## Configurable traffic measurement points

The traffic options include a **Measurement points** slider from **10 to 300 points**. The current default is **96**.

OffNet distributes the requested measurements across the complete selected rolling history:

```text
sample interval = history duration / measurement points
```

Examples:

- 1 minute / 75 points ≈ 0.8 seconds per measurement
- 1 minute / 300 points = 0.2 seconds per measurement
- 10 seconds / 300 points ≈ 0.033 seconds per measurement
- 10 minutes / 75 points = 8 seconds per measurement
- 10 minutes / 10 points = 60 seconds per measurement

This keeps memory usage bounded and lets the user choose the desired graph resolution without storing an unnecessarily large history.

## Statistics themes

The tray-menu statistics graph supports:

- Light
- Dark
- Sepia
- Ocean
- Matrix
- Hellfire
- Purple
- Aurora

The selected theme styles the graph background, grid, borders and supporting text. The separately configured Download, Upload and Offline-activity curve colors are preserved.

The permanent Windows-taskbar meter deliberately stays transparent so the real taskbar color, accent and transparency remain visible underneath it.

## Single tray status indicator

Version 1.3.3 removes the additional small OffNet status circle from the permanent taskbar throughput meter.

The normal OffNet notification-area icon remains the single status indicator:

- active + Internet
- device/driver disabled
- active but no Internet

The permanent throughput meter now contains only the traffic values, rolling graph and dynamic Mbit/s scale.


## Dynamic graph scaling

The throughput Y-axis no longer remains tied to an old peak for the entire history window. OffNet recalculates the graph scale from recent traffic at a configurable interval.

Default: **5 seconds**

Options range: **1–30 seconds**

The same adaptive scaling is used by both the tray-menu graph and the permanent taskbar meter. This makes low current traffic such as 0.90 Mbit/s visibly occupy the graph after an older high-throughput burst has passed the scale-refresh interval.

## Full-screen behavior

When the foreground application covers its monitor in true full-screen mode, OffNet temporarily:

- hides the permanent taskbar throughput meter;
- pauses traffic sampling for both graph views;
- closes an open traffic/tray popup if necessary.

The normal device-control state remains intact. When full-screen mode ends, OffNet re-establishes its byte-counter baselines and resumes monitoring without turning the full-screen pause into an artificial traffic spike.

## Application themes

The complete OffNet GUI can use:

- Muffin
- Light
- Dark
- Sepia
- Ocean
- Matrix
- Hellfire
- Purple
- Aurora

**Muffin** represents OffNet's original neutral/light appearance.

Theme palettes explicitly define foreground, secondary text, inputs, borders, selection colors and status colors to maintain readable contrast. Statistics themes remain independently selectable.

## Taskbar meter typography

The permanent taskbar meter now:

- displays current rates with **two decimal places**, for example `1.23 Mbit`;
- supports a configurable font;
- provides one **Text shadow** switch directly below the font option;
- applies the shadow consistently to all visible traffic/disk value labels and the dynamic scale label, or to none of them.

The current 1.7.4 default enables text shadow.


## Windows executable metadata

OffNet 1.7.2 explicitly embeds Windows version information in the generated executable instead of relying on compiler defaults.

The **Details** tab of `OffNet.exe` includes:

- File description: `OffNet - Network Device & Traffic Controller`
- File version: `1.6.0.0`
- Product name: `OffNet`
- Product version: `1.6.0`
- Company: `zeittresor`
- Copyright / MIT license reference
- Project/source reference: `https://github.com/zeittresor/OffNet`

The project/source URL is also embedded in the assembly description/trademark metadata so it remains associated with the compiled executable.

## Window icon

The icon embedded in `OffNet.exe` is now also reused by the normal OffNet main window and the Options dialog. The application therefore has consistent branding in Explorer, the executable, and WinForms title bars.


## Finer adaptive traffic scale in 1.5.2

The adaptive graph ceiling now uses much finer steps. OffNet still keeps approximately 10% headroom above the recent traffic peak, but it no longer jumps from around 100 Mbit/s directly to 150 Mbit/s.

Example:

- recent peak: about `98.9 Mbit/s`
- headroom target: about `108.8 Mbit/s`
- displayed graph ceiling: `110 Mbit/s`

This makes low and medium changes occupy more of the graph while still leaving a small visual margin above the highest recent value.


## Selectable telemetry streams

OffNet supports a fourth statistics stream: **Disk activity**.

The visible streams are individually selectable in **Options**:

- Download
- Upload
- Other network adapters
- Disk activity

Enable all four to show everything, or enable only the values you want. The same visibility selection applies to the tray-menu statistics graph and to the permanent Windows-taskbar meter.

Hidden streams are excluded from automatic Y-axis scaling. OffNet also avoids collecting hidden telemetry where practical; in particular, disk-performance queries are not made when the Disk activity stream is disabled.

## Disk activity

Disk activity is shown as the combined **read + write throughput of local physical disks**, converted to Mbit/s:

```text
Mbit/s = (bytes read + bytes written per second) × 8 / 1,000,000
```

The disk stream uses the Windows disk driver's cumulative `IOCTL_DISK_PERFORMANCE` counters through `DeviceIoControl`. This avoids WMI, PowerShell and language-dependent Windows Performance Counter names.

OffNet keeps handles to detected local `PhysicalDrive` devices and refreshes the device list periodically to account for attached or removed disks.

Original disk-activity color: **Deep Pink** (current default: #006C00). Like the network streams, it is configurable in Options.

The adaptive Y-axis considers only streams that are currently enabled. This is important when disk throughput is much higher than network traffic: hiding the disk stream prevents a fast SSD transfer from compressing the visible network curves.


## Independent scale participation

Each telemetry stream now has two independent options in **Options > Traffic overview**:

- whether the stream is **shown**;
- whether the stream **affects the automatic Y-axis scale**.

Default scale participation:

- Download: on
- Upload: on
- Offline network activity: on
- Disk activity: **off**

Disk throughput can therefore remain visible without a multi-gigabit SSD transfer flattening the primarily network-oriented graph. Hidden streams never affect scaling. If no visible stream is selected as a scale source, OffNet keeps the current scale instead of collapsing it on every refresh.

## Taskbar meter width

The permanent taskbar meter width is configurable from **260 to 720 pixels**. The current default is **370 px**. In inline mode, this is a minimum request and the meter can widen automatically up to 720 px. OffNet still clamps the actual overlay to the space available before the Windows notification area so it cannot blindly cover the tray.

## Taskbar text shadow

The taskbar text-shadow option now uses one shared, configurable shadow color for **all visible throughput values and the dynamic scale label**. The current default shadow color is #400040. The shadow color is configurable directly under the font/shadow controls.


## Device-change confirmation

OffNet can optionally ask for confirmation before changing PnP network-device state.

When **Ask for confirmation before enabling or disabling network devices** is enabled, both Activate and Disable actions from the tray and main window require confirmation.

When disabled, OffNet performs the requested device-state change immediately without an additional Yes/No dialog.

The confirmation option is enabled by default.

## Dynamic or fixed traffic scale

The statistics Y-axis can now operate in two modes:

- **Dynamic Y-axis scaling** — the existing adaptive scale, including the configurable refresh interval and per-stream `Affects scale` controls.
- **Fixed Y-axis maximum** — a user-defined maximum in Mbit/s.

Example: with a fixed maximum of `120 Mbit/s`, a real measured value of `130 Mbit/s` is still shown numerically as `130 Mbit/s`, but its curve is clipped to the top edge of the graph rather than expanding the scale.

The fixed maximum applies consistently to both the tray-menu statistics graph and the permanent taskbar meter.


## Optional system telemetry

OffNet supports optional current-value system telemetry. CPU/GPU/RAM/VRAM are **enabled by default in 1.7.8**; free-space readouts remain opt-in. Hardware telemetry stores only the latest sample; no additional history buffer is created.

Available metrics:

- CPU usage (%)
- GPU usage (%)
- RAM usage (%)
- dedicated VRAM usage (%)
- free space for up to three user-selected drives

System telemetry uses its own lightweight 2-second sampling timer instead of the traffic graph's potentially much faster sampling rate.

CPU and RAM are read directly from Windows system APIs. GPU activity uses Windows GPU performance counters. VRAM usage uses the dedicated-GPU-memory performance counter together with Windows' reported dedicated video-memory capacity. If the required Windows GPU counters/capacity information are unavailable, OffNet displays `N/A` rather than reporting a misleading zero.

### Free-space display and warnings

Each of the three free-space slots can independently configure:

- drive
- display unit: MiB, GiB or TiB
- optional low-free-space warning
- warning threshold in the selected unit

A low-space warning is emitted once when free space crosses below the configured threshold. It is re-armed only after free space has recovered above the threshold, preventing repeated notification spam.

Enabled system telemetry is shown in the tray statistics area. When the permanent taskbar throughput meter is enabled, a compact system-status line is also shown there. System telemetry never contributes to the Mbit/s graph Y-axis.

As with traffic monitoring, system telemetry sampling pauses while another application is in true full-screen mode.

## What's new in 1.7.8

- The traffic overview and System Telemetry panels in the tray icon menu now share a 430 px outer width, matching title insets, borders and host margins. Both independently retain their compact heights.
- New installations and Restore Defaults use the requested stacked taskbar profile: all four traffic streams and CPU/GPU/RAM/VRAM enabled, free-space slots off, 370 px meter, Tahoma, 60 seconds / 96 points, fixed 120 Mbit/s, Ocean/Hellfire, 5% utilization color steps. Explicit saved settings remain honored. CPU/GPU/RAM/VRAM monitoring can still be disabled separately.

## What's new in 1.7.7

- Stacked taskbar readouts share a single fitted font, common column edges, paired horizontal origins and equally sized marker slots: Download/CPU, Upload/GPU, Other/RAM, Disk/VRAM. Missing entries leave a gap if their counterpart is enabled; entirely unused pairs are omitted and drive readouts are appended.
- The new **Hardware values on the left (side-by-side mode)** switch reverses the order of the two groups in inline mode only. Default (unchecked): traffic left, hardware right. The choice is persisted, and existing configurations retain their original ordering.
- All color resolution, data collection and graph options remain available.

## What's new in 1.7.6

- System telemetry options now include **Load indicator color step**: 10%, 5% (default), 2%, 1% or 0.1%. This controls only CPU/GPU/RAM/VRAM marker colors, not numeric accuracy or the existing two-second hardware measurement interval. The current palette is generated once on first use and looked up thereafter; changing the option rebuilds it. Gray still means unavailable. Existing configurations without the new key use 5% steps.
- A coarser palette can make visual changes less frequent; it does not by itself reduce sampling or redraw frequency. All layouts and other options remain unchanged.

## What's new in 1.7.5

- Fixed the taskbar **Hardware values beside traffic** option: it now always selects the single readout row, never silently falls back to stacked mode. When both groups are enabled, OffNet expands the selected minimum width as needed (up to 720 px, limited by available taskbar space), sizes cells by actual text width and fits the font. At very limited widths some text may still be shortened. Disable the option to restore the previous stacked layout and configured width.
- The 1.7.4 continuous utilization gradients and all other settings remain unchanged.

## What's new in 1.7.4

- CPU, GPU, RAM and VRAM marker squares now use continuous RGB interpolation between green (0–10%), yellow (40%), orange (70%), red (95%) and deep red (100%). Gray remains reserved for unavailable values. Both taskbar and tray-menu displays use the same gradient; the configured text color remains unchanged. No extra sampling or animation.

## What's new in 1.7.3

- Purple **Other network adapters** reports RX + TX on unmanaged active interfaces at all times. Managed interface download/upload and unmanaged traffic are classified separately; virtual adapters are included when not selected for OffNet control. Interface-level counts can represent the same packets on different layers (e.g. a VPN and physical NIC); they are not a unique Internet-throughput total.
- For each traffic stream, choose numeric visibility, curve visibility and influence on the dynamic scale independently. Turn off all enabled curves for a larger numeric-only taskbar display; the scale label and graph disappear. Existing configurations default to curves on.
- CPU/GPU/RAM/VRAM have colored squares (the original four fixed stages were replaced by the smooth gradient in 1.7.4). Their text color remains configurable.
- Enable **Hardware values beside traffic (taskbar)** for one row of readouts above the graph. The original width-dependent fallback was removed in 1.7.5; the inline mode expands the meter where possible and never switches to stacked rows. Each row, graph and scale label has a separate clipped rectangle.
- Windows shutdown/logout no longer invokes the normal close-to-tray cancellation logic. OffNet stops monitoring and removes the tray display when the main window actually closes. It does not change the managed adapters' persistent PnP state when exiting.
- Optional `Test_OffNet.cmd` compiles and runs non-invasive regression checks on Windows. The normal `Build_OffNet.cmd` remains unchanged apart from version metadata. No extra runtime dependencies.

## 1.7.2 requested defaults and telemetry presentation

Fresh configurations and **Restore defaults** now use the requested Ocean/Hellfire profile: both traffic views enabled, Tahoma, taskbar shadow `#400040`, 370 px width, 1 minute / 96 points, fixed 120 Mbit/s scale, 1-second dynamic refresh value, Download/Upload scale influence enabled, Offline/Disk scale influence disabled, and disk activity color `#006C00`.

A new **System telemetry text color** option controls CPU/GPU/RAM/VRAM and free-space live values. System telemetry is centered and distributed evenly across the taskbar statistics width. In the tray popup, CPU/GPU/RAM/VRAM are centered in equal cells while free-space values remain on separate lines.

Free-space warning checkboxes remain readable and configurable even when a free-space display slot is disabled; warning evaluation still remains inactive until the slot itself is enabled.

## What's new in 1.7.1 build fix

OffNet 1.7.1 fixes a source-generation typo in 1.7.0 where the
`DISK_PERFORMANCE` struct declaration appeared twice consecutively.

That typo caused the classic .NET Framework C# compiler to report:

- `CS1514: { expected`
- `CS1513: } expected`
- `CS0102: NativeMethods already contains a definition for DISK_PERFORMANCE`

No telemetry feature was intentionally changed by this fix.
