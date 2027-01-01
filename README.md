# Gorstak Benchmark

Run a set of Windows performance tests, check recent system errors and save a screenshot of the results. Use the same build and similar background load when comparing two runs.

**GPU test changed in 0.0.6.** Versions up to 0.0.5 timed CPU math for the GPU score. From 0.0.6 it runs an integer workload on the first working OpenCL GPU, checks sample results and skips unavailable GPUs. Old and new scores cannot be compared. This measures compute throughput, not game frame rates.

## Install

Download the latest version from [GitHub Releases](https://github.com/Gorstaks/Benchmark/releases/latest).

Choose one installation method in PowerShell. Add the Gorstaks bucket once per Windows account, then run the install command.

**WinGet**

```powershell
winget install --id Gorstaks.Benchmark --exact --source winget
```

**Scoop**

```powershell
scoop bucket add gorstaks https://github.com/Gorstaks/scoop-bucket
scoop install gorstaks/benchmark
```

Use the same manager for updates.

- `winget upgrade --id Gorstaks.Benchmark --exact --source winget`
- `scoop update gorstaks/benchmark`

The Scoop command is `gorstak-benchmark`.

## What the numbers mean

- The CPU, memory and disk tests time specific operations. Cache state, power settings and background tasks affect the result.
- The optional network test uses a ping and a download. It consumes data and depends on the remote endpoint.
- Percentages compare results with the project's reference scores. They are neither hardware utilization nor a percentile among other PCs.
- The optional event log view highlights recorded hardware errors, driver crashes and reboots. A recent error is a clue to investigate. An empty list cannot rule out a fault.

## CPU/GPU performance balance

The dashboard compares each component with its own reference score. A CPU at 95% and a GPU at 70% are 25 percentage points apart. That counts as a moderate imbalance with the GPU lower.

| Gap in percentage points | Rating |
| --- | --- |
| Below 10 | Balanced |
| 10 to under 20 | Minor imbalance |
| 20 to under 35 | Moderate imbalance |
| 35 or more | Significant imbalance |

The lower score flags a possible bottleneck. Check the game or application you care about because the limiting component depends on the workload. If either test is unavailable, the dashboard skips the comparison and JSON reports a null balance.

## Build & Run

Requires Windows 10/11 with .NET Framework 4.8 (built-in).

```cmd
build.bat
```

Output: `releases\0.0.6\Benchmark.exe`

Building overwrites the local executable at that path.

---

## Reference Scores

These are project-specific reference values. The GPU baseline is rounded from a local RTX 5070 run. The overall raw score averages unlike units and can be dominated by the CPU. Compare individual tests instead.

| Component | Reference | Test Method |
|-----------|-----------|-------------|
| CPU | 36,000,000 | Primes to 50K + 1M sqrtx |
| Memory | 2,030,000 | 10M array ops + 100K random access |
| Disk | 3,600 | 100 MB sequential R/W (MB/s avg) |
| GPU | 1,900,000 | Millions of 32-bit xorshift steps per second, 12 timed dispatches after warm-up |
| Network | 115 | Latency and download test |

---

## Files

| File | Description |
|------|-------------|
| `Program.cs` | Entry point |
| `MainForm.cs` | WinForms GUI - dark theme, pie chart, system analysis card, screenshot |
| `BenchmarkEngine.cs` | Async benchmark runner with WMI hardware detection |
| `BenchmarkResults.cs` | Results model - scoring, HTML/JSON/text export |
| [GpuTest.cs](GpuTest.cs) | OpenCL kernel, timing and result checks |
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
- **Publish manually:** authenticate `gh` with `gh auth login`, then run `gh release create v<VERSION> <path-to-Benchmark.exe> --title "Benchmark <VERSION>" --generate-notes`; alternatively create the tag/release in GitHub and upload the executable. Check workflow triggers before publishing manually.

## Code signing policy

Original project code is available under the [MIT license](LICENSE). Third-party components and artwork retain their own terms. See the [Code signing policy](SIGNING.md) for the proposed signing process, privacy information and removal instructions. No application has been submitted by this workflow. Existing downloads have not been signed through this workflow.
