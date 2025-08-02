using ResumeAnalyzerBackend.Models;

namespace ResumeAnalyzerBackend.Services
{
    public class AIAnalyzerService
    {
        public ResumeAnalysisResult Analyze(ResumeData resume, string jobDescription)
        {
            // Simulate skill matching
            var keywords = jobDescription.ToLower().Split(new[] { ',', '.', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int matchedSkills = resume.Skills.Count(skill => keywords.Contains(skill.ToLower()));

            double score = (double)matchedSkills / resume.Skills.Count * 100;

            return new ResumeAnalysisResult
            {
                ResumeData = resume,
                MatchScore = Math.Round(score, 2),
                Summary = $"Resume matches {matchedSkills} skills out of {resume.Skills.Count}"
            };
        }
    }
}
