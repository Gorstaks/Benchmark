using System;
using System.Globalization;
using System.Text;

namespace GorstakBenchmark
{
    public class BenchmarkResults
    {
        public string CpuName { get; set; }
        public int CpuCores { get; set; }
        public int CpuThreads { get; set; }
        public double CpuScore { get; set; }
        public double CpuPercent { get; set; }

        public double TotalRamGB { get; set; }
        public double MemoryScore { get; set; }
        public double MemoryPercent { get; set; }

        public string DiskDrive { get; set; }
        public double DiskScore { get; set; }
        public double DiskPercent { get; set; }

        public string GpuName { get; set; }
        public double GpuScore { get; set; }
        public double GpuPercent { get; set; }

        public double NetworkScore { get; set; }
        public double NetworkPercent { get; set; }
        public bool NetworkTested { get; set; }

        public double OverallScore { get; set; }
        public double OverallPercent { get; set; }


        private bool HasBalance { get { return CpuScore > 0 && GpuScore > 0; } }
        private double GapPoints { get { return Math.Round(Math.Abs(CpuPercent - GpuPercent), 1); } }
        private string BalanceRating
        {
            get
            {
                if (GapPoints < 10) return "Balanced";
                if (GapPoints < 20) return "Minor imbalance";
                if (GapPoints < 35) return "Moderate imbalance";
                return "Significant imbalance";
            }
        }
        private string LowerComponent
        {
            get { return GapPoints < 10 ? null : (CpuPercent < GpuPercent ? "CPU" : "GPU"); }
        }

        public string BalanceText
        {
            get
            {
                if (!HasBalance) return "CPU/GPU balance unavailable";
                return string.Format("CPU/GPU balance: {0} ({1:N1} pts{2})", BalanceRating, GapPoints,
                    LowerComponent == null ? "" : ", " + LowerComponent + " lower");
            }
        }

        public const string BalanceNote = "Actual bottlenecks depend on the workload.";
        public DateTime RunDate { get; set; }
        public string OsName { get; set; }

        public SystemAnalysisResult SystemAnalysis { get; set; }

        private static double Cap(double p) { return Math.Round(p, 1); }

        public string GetShareableText()
        {
            double overall = OverallPercent;
            var sb = new StringBuilder();
            sb.AppendFormat("Gorstak Benchmark v0.0.5 | Overall: {0:N0} ({1}%) | CPU:{2}% GPU:{3} RAM:{4}% Disk:{5}% Net:{6}% | OpenCL: {7} | {8:yyyy-MM-dd}",
                OverallScore, overall, Cap(CpuPercent), (GpuScore > 0 ? Cap(GpuPercent) + "%" : "N/A"), Cap(MemoryPercent), Cap(DiskPercent), Cap(NetworkPercent), GpuName, RunDate);
            sb.AppendFormat(" | {0}. {1}", BalanceText, BalanceNote);

            if (SystemAnalysis != null)
                sb.AppendFormat(" | Health: {0}", SystemAnalysis.OverallHealth);

            return sb.ToString();
        }

        public string GetJson()
        {
            var sb = new StringBuilder();
            var c = CultureInfo.InvariantCulture;
            sb.Append("{\r\n");
            sb.AppendFormat(c, "  \"cpu\": {{\"score\": {0}, \"percent\": {1}, \"name\": \"{2}\"}},\r\n", CpuScore, CpuPercent, EscapeJson(CpuName ?? ""));
            sb.AppendFormat(c, "  \"memory\": {{\"score\": {0}, \"percent\": {1}, \"ramGB\": {2}}},\r\n", MemoryScore, MemoryPercent, TotalRamGB);
            sb.AppendFormat(c, "  \"disk\": {{\"score\": {0}, \"percent\": {1}, \"drive\": \"{2}\"}},\r\n", DiskScore, DiskPercent, EscapeJson(DiskDrive ?? ""));
            if (GpuScore > 0) sb.AppendFormat(c, "  \"gpu\": {{\"score\": {0}, \"percent\": {1}, \"name\": \"{2}\"}},\r\n", GpuScore, GpuPercent, EscapeJson(GpuName ?? ""));
            else sb.Append("  \"gpu\": null,\r\n");
            if (HasBalance)
                sb.AppendFormat(c, "  \"balance\": {{\"rating\": \"{0}\", \"gapPoints\": {1}, \"lower\": {2}}},\r\n",
                    BalanceRating, GapPoints, LowerComponent == null ? "null" : "\"" + LowerComponent + "\"");
            else sb.Append("  \"balance\": null,\r\n");
            sb.AppendFormat(c, "  \"network\": {{\"score\": {0}, \"percent\": {1}}},\r\n", NetworkScore, NetworkPercent);
            sb.AppendFormat(c, "  \"overall\": {{\"score\": {0}, \"percent\": {1}}},\r\n", OverallScore, OverallPercent);

            if (SystemAnalysis != null)
            {
                sb.Append("  \"systemAnalysis\": {\r\n");
                sb.AppendFormat(c, "    \"health\": \"{0}\",\r\n", EscapeJson(SystemAnalysis.OverallHealth ?? ""));
                sb.AppendFormat(c, "    \"motherboard\": \"{0}\",\r\n", EscapeJson(SystemAnalysis.Motherboard ?? ""));
                sb.AppendFormat(c, "    \"bios\": \"{0}\",\r\n", EscapeJson(SystemAnalysis.BiosVersion ?? ""));
                sb.AppendFormat(c, "    \"ram\": \"{0}\",\r\n", EscapeJson(SystemAnalysis.RamModules ?? ""));
                sb.AppendFormat(c, "    \"gpuDriver\": \"{0}\",\r\n", EscapeJson(SystemAnalysis.GpuDriver ?? ""));
                sb.AppendFormat(c, "    \"wheaErrors\": {0},\r\n", SystemAnalysis.WheaErrorCount);
                sb.AppendFormat(c, "    \"gpuCrashes\": {0},\r\n", SystemAnalysis.GpuCrashCount);
                sb.AppendFormat(c, "    \"rebootsLast24h\": {0},\r\n", SystemAnalysis.RecentRebootCount);
                sb.Append("    \"issues\": [");
                for (int i = 0; i < SystemAnalysis.Issues.Count; i++)
                {
                    if (i > 0) sb.Append(", ");
                    sb.AppendFormat("\"{0}\"", EscapeJson(SystemAnalysis.Issues[i]));
                }
                sb.Append("]\r\n  },\r\n");
            }

            sb.AppendFormat(c, "  \"date\": \"{0}\",\r\n", RunDate.ToString("o"));
            sb.AppendFormat(c, "  \"os\": \"{0}\"\r\n", EscapeJson(OsName ?? ""));
            sb.Append("}");
            return sb.ToString();
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        public string GetHtmlReport()
        {
            var sb = new StringBuilder();
            sb.Append(@"<!DOCTYPE html>
<html><head><meta charset=""utf-8""><title>Benchmark Results</title>
<style>body{font-family:Segoe UI,sans-serif;max-width:700px;margin:40px auto;padding:20px;background:#0d0e16;color:#e2e4eb;}
h1{color:#6366f1;} h2{color:#a78bfa;margin-top:24px;} .score{font-size:1.2em;font-weight:bold;color:#6366f1;}
.bar{height:20px;background:#1a1c28;border-radius:4px;margin:4px 0;overflow:hidden;}
.bar-fill{height:100%;background:linear-gradient(90deg,#6366f1,#3b82f6);border-radius:4px;}
table{width:100%;border-collapse:collapse;} td{padding:8px;border-bottom:1px solid #2a2d3a;}
.good{color:#22d3ee;} .warning{color:#fbbf24;} .critical{color:#ef4444;} .minor{color:#a78bfa;}
</style></head><body>");
            sb.AppendFormat("<h1>Gorstak Benchmark v0.0.5</h1>\r\n");
            sb.AppendFormat("<p><strong>Date:</strong> {0:yyyy-MM-dd HH:mm}</p>\r\n", RunDate);
            sb.AppendFormat("<p><strong>Overall Score:</strong> <span class=\"score\">{0:N0}</span> ({1}%)</p>\r\n", OverallScore, OverallPercent);
            sb.AppendFormat("<p><strong>{0}</strong> {1}</p>\r\n", BalanceText, BalanceNote);
            sb.Append("<table>\r\n");
            AppendHtmlRow(sb, "CPU", CpuScore, CpuPercent);
            if (GpuScore > 0) AppendHtmlRow(sb, "OpenCL GPU", GpuScore, GpuPercent);
            else sb.AppendLine("<tr><td>GPU</td><td colspan='2'>Unavailable</td></tr>");
            AppendHtmlRow(sb, "Memory", MemoryScore, MemoryPercent);
            AppendHtmlRow(sb, "Disk", DiskScore, DiskPercent);
            AppendHtmlRow(sb, "Network", NetworkScore, NetworkPercent);
            sb.Append("</table>\r\n");

            if (SystemAnalysis != null)
            {
                string healthClass = "minor";
                if (SystemAnalysis.OverallHealth == "Good") healthClass = "good";
                else if (SystemAnalysis.OverallHealth == "Warning") healthClass = "warning";
                else if (SystemAnalysis.OverallHealth == "Critical") healthClass = "critical";

                sb.AppendFormat("<h2>System Health: <span class=\"{0}\">{1}</span></h2>\r\n", healthClass, SystemAnalysis.OverallHealth);
                sb.AppendFormat("<p>Motherboard: {0} | BIOS: {1}</p>\r\n", SystemAnalysis.Motherboard, SystemAnalysis.BiosVersion);
                sb.AppendFormat("<p>RAM: {0}</p>\r\n", SystemAnalysis.RamModules);
                sb.AppendFormat("<p>GPU Driver: {0} ({1})</p>\r\n", SystemAnalysis.GpuDriver, SystemAnalysis.GpuDriverDate);
                sb.Append("<ul>\r\n");
                foreach (var issue in SystemAnalysis.Issues)
                    sb.AppendFormat("<li>{0}</li>\r\n", issue);
                sb.Append("</ul>\r\n");
            }

            sb.Append("<p><small>Gorstak Benchmark Suite v0.0.5</small></p>\r\n</body></html>");
            return sb.ToString();
        }

        private static void AppendHtmlRow(StringBuilder sb, string name, double score, double percent)
        {
            sb.AppendFormat("<tr><td>{0}</td><td>{1:N0}</td><td>{2}%</td><td><div class=\"bar\"><div class=\"bar-fill\" style=\"width:{3}%\"></div></div></td></tr>\r\n",
                name, score, percent, Math.Min(percent, 200));
        }
    }
}
