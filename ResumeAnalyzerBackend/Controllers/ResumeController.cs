using Microsoft.AspNetCore.Mvc;
using ResumeAnalyzerBackend.Services;

namespace ResumeAnalyzerBackend.Controllers

{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeController : ControllerBase
    {
        private readonly ResumeParserService _parserService;
        private readonly AIAnalyzerService _aiService;

        public ResumeController()
        {
            _parserService = new ResumeParserService();
            _aiService = new AIAnalyzerService();
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadResume([FromForm] IFormFile resumeFile, [FromForm] string jobDescription)
        {
            if (resumeFile == null || resumeFile.Length == 0)
                return BadRequest("No File uploaded.");

            var extractedText = _parserService.ExtractDataFromFile(resumeFile);
            if(extractedText == "Invalid File")
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType, "Only PDF, DOCX, or TXT files are allowed.");
            }
                
            var parsedResume = _parserService.Parse(extractedText);
            var analysisResult = _aiService.Analyze(parsedResume, jobDescription);
            return Ok(analysisResult);
        }
    }
}
