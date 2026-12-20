# Gorstak Benchmark v0.0.5

> .NET Framework 4.8 WinForms system benchmark with integrated health analysis. Dark-themed GUI with pie charts, bottleneck detection, system event log scanning, and screenshot export. 413 KB, no runtime install needed.

---

## Overview

Comprehensive system performance testing with CPU, Memory, Disk, GPU, and Network benchmarks plus a system health analysis that scans Windows event logs for hardware errors, GPU crashes, WHEA issues, and reboot patterns.

### Features

- **CPU Benchmark** - Prime calculation (to 50K) + 1M math operations
- **Memory Benchmark** - 10M element array + 100K random access
- **Disk Benchmark** - 100 MB sequential R/W with WriteThrough (bypasses OS cache)
- **GPU Benchmark** - 200x200 matrix multiplication + 100K trig operations
- **Network Benchmark** - Latency (ping) + 10 MB download speed test (1 Gbit = 100%)
- **Bottleneck Detection** - CPU vs GPU imbalance with severity rating
- **System Health Analysis** - Scans event logs for:
  - WHEA hardware errors (memory/PCIe)
  - GPU driver crashes (nvlddmkm/TDR)
  - Reboot frequency (last 24h)
  - ACPI BIOS warnings
  - Bluetooth adapter errors
- **Screenshot Export** - Captures full results + system analysis as JPG/PNG

---

## Build & Run

Requires Windows 10/11 with .NET Framework 4.8 (built-in).

```cmd
build.bat
```

Output: `releases\0.0.5\Benchmark.exe` (413 KB)

Or just download from [Releases](https://github.com/Gorstaks/Benchmark/releases).

---

## Reference Scores

Calibrated so a high-end system (Core Ultra 7 265KF / RTX 5070 / 32GB DDR5-7200 / 990 EVO Plus) scores ~100%.

| Component | Reference | Test Method |
|-----------|-----------|-------------|
| CPU | 36,000,000 | Primes to 50K + 1M sqrtx |
| Memory | 2,030,000 | 10M array ops + 100K random access |
| Disk | 3,600 | 100 MB sequential R/W (MB/s avg) |
| GPU | 630,000 | 200x200 matrix multiply + 100K trig |
| Network | 545 | Latency + download speed (1 Gbit = 100%) |

---

## Files

| File | Description |
|------|-------------|
| `Program.cs` | Entry point |
| `MainForm.cs` | WinForms GUI - dark theme, pie chart, system analysis card, screenshot |
| `BenchmarkEngine.cs` | Async benchmark runner with WMI hardware detection |
| `BenchmarkResults.cs` | Results model - scoring, bottleneck, HTML/JSON/text export |
| `SystemAnalysis.cs` | Event log scanner - WHEA, GPU crashes, reboots, ACPI, health rating |
| `build.bat` | Build script (csc.exe, .NET Framework 4.8) |

---

## License & Disclaimer

The MIT license governs use of this project. Run benchmarks on computers you are authorized to test.
Provided "AS IS" without warranties of any kind.

---

<p align="center">
  <sub>Built by <strong>Gorstak</strong></sub>
</p>

## Release and build dependencies

- **Dependencies:** Windows and the .NET Framework 4.8 compiler (`csc.exe`); no third-party package restore is required.
- **Version:** update the `VERSION` value in `build.bat`.
- **Build:** run `build.bat` from the repository root; the executable is emitted under `releases\<version>`.
- **Publish manually:** authenticate `gh` with `gh auth login`, then run `gh release create v<VERSION> <path-to-Benchmark.exe> --title "Benchmark <VERSION>" --generate-notes`; alternatively create the tag/release in GitHub and upload the executable. Pushing code does not build or publish a release.

## Code signing policy

Original project code is available under the [MIT license](LICENSE). Third-party components and artwork retain their own terms. See the [Code signing policy](SIGNING.md) for the proposed signing process, privacy information and removal instructions. No application has been submitted by this workflow. Existing downloads have not been signed through this workflow.
