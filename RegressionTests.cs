// Optional, non-invasive Windows regression checks. No adapter state changes.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace OffNet
{
    internal static class RegressionTests
    {
        private static void Check(bool condition, string name)
        {
            if (!condition) throw new Exception("FAIL: " + name);
            Console.WriteLine("[OK] " + name);
        }

        private static bool SameColor(Color left, Color right)
        {
            return left.ToArgb() == right.ToArgb();
        }

        [STAThread]
        private static int Main()
        {
            try
            {
                AppSettings settings = new AppSettings();
                Check(settings.ShowCpuUsage && settings.ShowGpuUsage &&
                    settings.ShowRamUsage && settings.ShowVramUsage &&
                    settings.ShowTaskbarTrafficMeter && settings.ShowTrafficOverview &&
                    !settings.TelemetryInline && !settings.TelemetryHardwareFirst &&
                    settings.ShowDownloadStream && settings.ShowUploadStream &&
                    settings.ShowOfflineActivityStream && settings.ShowDiskActivityStream &&
                    !settings.DynamicTrafficScale && settings.FixedTrafficScaleMbps == 120.0 &&
                    settings.TaskbarMeterWidth == 370 && settings.TrafficSamplePoints == 96 &&
                    settings.TrafficHistorySeconds == 60 &&
                    !settings.FreeSpaceDriveEnabled[0] && !settings.FreeSpaceDriveEnabled[1] &&
                    !settings.FreeSpaceDriveEnabled[2],
                    "requested standard profile with stacked hardware and traffic");
                Rectangle popupHeader = StatisticsPopupLayout.HeaderBounds(StatisticsPopupLayout.PanelWidth);
                Check(StatisticsPopupLayout.PanelWidth == 430 &&
                    popupHeader.Left == StatisticsPopupLayout.ContentInset &&
                    StatisticsPopupLayout.PanelWidth - popupHeader.Right == StatisticsPopupLayout.ContentInset,
                    "common symmetric popup panel and header width");
                settings.ShowGpuUsage = false;
                Check(!settings.Clone().ShowGpuUsage, "explicitly disabled hardware stays disabled in cloned settings");
                settings.ShowGpuUsage = true;

                Check(settings.HasVisibleCurves && !settings.TelemetryInline, "backward-compatible defaults");
                settings.ShowDownloadCurve = false;
                settings.ShowUploadCurve = false;
                settings.ShowOfflineActivityCurve = false;
                settings.ShowDiskActivityCurve = false;
                Check(!settings.HasVisibleCurves && settings.ShowDownloadStream &&
                    settings.ShowUploadStream && settings.ShowOfflineActivityStream &&
                    settings.ShowDiskActivityStream, "numeric-only streams");
                settings.TelemetryInline = true;
                AppSettings clone = settings.Clone();
                Check(clone.TelemetryInline && !clone.HasVisibleCurves, "clone preserves new options");
                Check(!new AppSettings().TelemetryHardwareFirst, "traffic remains left by default");
                clone.TelemetryHardwareFirst = true;
                Check(clone.Clone().TelemetryHardwareFirst, "hardware side choice survives cloning");
                MeterReadout download = new MeterReadout("Download", Color.Blue, Color.Blue, "▼");
                MeterReadout upload = new MeterReadout("Upload", Color.Orange, Color.Orange, "▲");
                MeterReadout other = new MeterReadout("Other", Color.Purple, Color.Purple, "◆");
                MeterReadout disc = new MeterReadout("Disc", Color.Green, Color.Green, "■");
                MeterReadout cpu = new MeterReadout("CPU", Color.White, Color.Green);
                MeterReadout gpu = new MeterReadout("GPU", Color.White, Color.Green);
                MeterReadout ram = new MeterReadout("RAM", Color.White, Color.Yellow);
                MeterReadout vram = new MeterReadout("VRAM", Color.White, Color.Yellow);
                MeterReadout drive = new MeterReadout("C: 20 GiB", Color.White, null);
                List<MeterReadout> top, bottom;
                List<MeterReadout> fullHardware = new List<MeterReadout> { cpu, gpu, ram, vram };
                List<MeterReadout> fullTraffic = new List<MeterReadout> { download, upload, other, disc };
                TaskbarTrafficForm.BuildStackedColumns(fullTraffic.ToArray(), fullHardware,
                    new bool[] { true, true, true, true }, out top, out bottom);
                Check(top.Count == 4 && bottom.Count == 4 &&
                    top[0] == download && bottom[0] == cpu && top[1] == upload && bottom[1] == gpu &&
                    top[2] == other && bottom[2] == ram && top[3] == disc && bottom[3] == vram,
                    "four paired columns with shared ordering");
                TaskbarTrafficForm.BuildStackedColumns(new MeterReadout[] { download, null, other, null },
                    new List<MeterReadout> { gpu, ram, drive }, new bool[] { false, true, true, false },
                    out top, out bottom);
                Check(top.Count == 4 && bottom.Count == 4 && top[0] == download && bottom[0] == null &&
                    top[1] == null && bottom[1] == gpu && top[2] == other && bottom[2] == ram &&
                    top[3] == null && bottom[3] == drive,
                    "disabled metrics do not shift correspondence, drive appended");
                List<MeterReadout> trafficFirst = TaskbarTrafficForm.CombineReadouts(fullTraffic, fullHardware, false);
                List<MeterReadout> hardwareFirst = TaskbarTrafficForm.CombineReadouts(fullTraffic, fullHardware, true);
                Check(trafficFirst[0] == download && trafficFirst[4] == cpu &&
                    hardwareFirst[0] == cpu && hardwareFirst[4] == download,
                    "inline left/right selection");
                Check(TaskbarTrafficForm.UseInlineLayout(true, 4, 4) &&
                    TaskbarTrafficForm.UseInlineLayout(true, 4, 7) &&
                    !TaskbarTrafficForm.UseInlineLayout(false, 4, 4) &&
                    TaskbarTrafficForm.UseInlineLayout(false, 0, 4) &&
                    TaskbarTrafficForm.UseInlineLayout(false, 4, 0),
                    "inline selection is authoritative, stacked mode remains available");
                int[] metricWidths = { 76, 80, 85, 78, 70, 72, 72, 86 };
                foreach (int totalWidth in new int[] { 180, 260, 370, 600, 720 })
                {
                    int[] edges = MeterReadoutRenderer.AllocateCellEdges(totalWidth, metricWidths);
                    Check(edges[0] == 0 && edges[edges.Length - 1] == totalWidth,
                        "inline cells fill width " + totalWidth);
                    for (int i = 1; i < edges.Length; i++)
                        if (edges[i] <= edges[i - 1]) throw new Exception("FAIL: invalid inline cell");
                }
                int[] unequal = MeterReadoutRenderer.AllocateCellEdges(100, new int[] { 20, 50, 30 });
                Check(unequal[1] == 20 && unequal[2] == 70,
                    "different text lengths get different cell widths");
                clone.ShowOfflineActivityCurve = true;
                Check(clone.IsCurveVisible(2) && !settings.IsCurveVisible(2), "independent clone");
                clone.ShowOfflineActivityStream = false;
                Check(!clone.IsCurveVisible(2), "hidden value also hides curve");
                Check(SameColor(SystemTelemetryFormatter.UsageColor(0, 1), Color.FromArgb(0, 176, 80)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(10, 1), Color.LimeGreen) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(40, 1), Color.Gold) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(70, 1), Color.DarkOrange) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(95, 1), Color.Red) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(100, 1), Color.FromArgb(224, 0, 0)),
                    "usage gradient anchor colors");
                Check(SameColor(SystemTelemetryFormatter.UsageColor(25, 1), Color.FromArgb(153, 210, 25)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(55, 1), Color.FromArgb(255, 178, 0)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(82.5, 1), Color.FromArgb(255, 70, 0)),
                    "interpolated intermediate usage colors");
                Check(SameColor(SystemTelemetryFormatter.UsageColor(null, 1), Color.Gray) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(Double.NaN, 1), Color.Gray) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(Double.PositiveInfinity, 1), Color.Gray) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(Double.NegativeInfinity, 1), Color.Gray) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(-1, 1), SystemTelemetryFormatter.UsageColor(0, 1)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(101, 1), SystemTelemetryFormatter.UsageColor(100, 1)),
                    "invalid values and gradient clamping");
                HashSet<int> distinctUsageColors = new HashSet<int>();
                Color previousUsageColor = SystemTelemetryFormatter.UsageColor(0, 1);
                for (int step = 0; step <= 1000; step++)
                {
                    Color next = SystemTelemetryFormatter.UsageColor(step / 10.0, 1);
                    distinctUsageColors.Add(next.ToArgb());
                    if (Math.Abs(next.R - previousUsageColor.R) > 2 ||
                        Math.Abs(next.G - previousUsageColor.G) > 2 ||
                        Math.Abs(next.B - previousUsageColor.B) > 2)
                        throw new Exception("FAIL: gradient continuity at " + (step / 10.0).ToString("0.0") + "%");
                    previousUsageColor = next;
                }
                Console.WriteLine("[OK] gradient continuity across 1001 samples");
                Check(distinctUsageColors.Count > 250, "more than 250 distinct color shades");

                Check(new AppSettings().UsageColorStepTenths == 50 &&
                    AppSettings.NormalizeUsageColorStep(123) == 50,
                    "default and invalid color resolution use 5 percent steps");
                settings.UsageColorStepTenths = 20;
                Check(settings.Clone().UsageColorStepTenths == 20, "color resolution survives clone");
                foreach (int resolution in new int[] { 100, 50, 20, 10, 1 })
                {
                    HashSet<int> shades = new HashSet<int>();
                    for (int step = 0; step <= 1000; step++)
                        shades.Add(SystemTelemetryFormatter.UsageColor(step / 10.0, resolution).ToArgb());
                    int expected = resolution == 1 ? 549 : 1000 / resolution + 1;
                    Check(shades.Count == expected, "expected palette size at " + resolution + " tenths of a percent");
                }
                Check(SameColor(SystemTelemetryFormatter.UsageColor(21.3, 50),
                    SystemTelemetryFormatter.UsageColor(20, 1)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(23, 50),
                    SystemTelemetryFormatter.UsageColor(25, 1)) &&
                    SameColor(SystemTelemetryFormatter.UsageColor(21.3),
                    SystemTelemetryFormatter.UsageColor(21.3, 50)),
                    "nearest palette color and default resolution");
                // Leave the remaining tests using the default resolution.
                settings.UsageColorStepTenths = AppSettings.DefaultUsageColorStepTenths;

                settings.DynamicTrafficScale = true;
                settings.ScaleDownloadStream = false;
                settings.ScaleUploadStream = false;
                settings.ScaleOfflineActivityStream = true;
                settings.ScaleDiskActivityStream = false;
                List<TrafficSample> samples = new List<TrafficSample>();
                samples.Add(new TrafficSample {
                    TimestampUtc = DateTime.UtcNow.AddSeconds(-5),
                    OfflineActivityMbps = 98.9,
                    DiskActivityMbps = 9000.0
                });
                double maximum = new TrafficScaleState().GetMaximum(samples, 1, settings);
                Check(Math.Abs(maximum - 110.0) < 0.0001,
                    "other-adapter rate contributes even with curve off, latest sample retained");
                settings.DynamicTrafficScale = false;
                settings.FixedTrafficScaleMbps = 120.0;
                Check(new TrafficScaleState().GetMaximum(samples, 1, settings) == 120.0,
                    "fixed scale stays fixed");

                settings.ShowCpuUsage = true;
                settings.ShowGpuUsage = true;
                settings.ShowRamUsage = true;
                settings.ShowVramUsage = true;
                SystemTelemetrySnapshot telemetry = new SystemTelemetrySnapshot();
                telemetry.CpuPercent = 10;
                telemetry.GpuPercent = 40;
                telemetry.RamPercent = 70;
                telemetry.VramPercent = 95;
                telemetry.FreeSpace.Add(new FreeSpaceValue { Slot = 0, DrivePath = @"C:\",
                    Unit = "GiB", Available = true, Value = 50 });
                List<MeterReadout> items = SystemTelemetryFormatter.BuildReadouts(settings, telemetry, true);
                Check(items.Count == 4 && items[0].Text.StartsWith("CPU ") &&
                    items[3].Text.StartsWith("VRAM ") &&
                    items[0].MarkerColor.HasValue && items[3].MarkerColor.HasValue,
                    "hardware labels, colored markers and no disabled drive readout");
                settings.FreeSpaceDriveEnabled[0] = true;
                Check(SystemTelemetryFormatter.BuildReadouts(settings, telemetry, true).Count == 5,
                    "enabled drive readout");

                Console.WriteLine("All regression checks passed.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
        }
    }
}
