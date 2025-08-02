namespace ResumeAnalyzerBackend.Models
{
    public class ResumeAnalysisResult
    {
        public ResumeData ResumeData { get; set; }
        public double MatchScore { get; set; }
        public string Summary { get; set; }
    }
}
