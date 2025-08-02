using DocumentFormat.OpenXml.Packaging;
using ResumeAnalyzerBackend.Models;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace ResumeAnalyzerBackend.Services
{
    public class ResumeParserService
    {
        enum Ext
        {
            pdf,
            docx,
            txt
        };

        public string ExtractDataFromFile(IFormFile file)
        { 
        var extension = Path.GetExtension(file.FileName).ToLower().Substring(1);
            if(extension.Equals(Ext.pdf.ToString()))
            {
                return ExtractFromPdf(file);
            }
            else if(extension.Equals(Ext.docx.ToString()))
            {
        return ExtractFromDocx(file);
            }
            else if(extension.Equals(Ext.txt.ToString()))
            {
                return ExtractFromText(file);
            }
            else
            {
                return "Invalid File";
            }
        
        }

        public string ExtractFromDocx(IFormFile file)
        {
           using var stream = new MemoryStream();
            file.CopyTo(stream);
            using var wordDoc = WordprocessingDocument.Open(stream, false);
            var body = wordDoc.MainDocumentPart.Document.Body;
            return body?.InnerText ?? "";
        }

        public string ExtractFromPdf(IFormFile file)
        {
            using var pdf = PdfDocument.Open(file.OpenReadStream());
            var text = string.Join(" ", pdf.GetPages().Select(p => p.Text));
            return text;
        }

        public string ExtractFromText(IFormFile file)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            return reader.ReadToEnd();
        }


        public ResumeData Parse(string text)
        {
            // Dummy parsing logic — replace with actual NLP
            var resume = new ResumeData
            {
                Name = Regex.Match(text, @"Name:\s*(.+)").Groups[1].Value,
                Email = Regex.Match(text, @"[\w\.-]+@[\w\.-]+\.\w+").Value,
                Skills = Regex.Matches(text, @"Skills:\s*(.+)").Cast<Match>()
                            .Select(m => m.Groups[1].Value.Split(','))
                            .SelectMany(x => x.Select(s => s.Trim()))
                            .Distinct()
                            .ToList(),
                Education = Regex.Match(text, @"Education:\s*(.+)").Groups[1].Value,
                Experience = Regex.Match(text, @"Experience:\s*(.+)").Groups[1].Value
            };

            return resume;
        }
    }
}
