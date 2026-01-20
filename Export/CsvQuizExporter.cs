using Contract.DTOs;
using Contract.Exporter;
using Model.Entities;
using System.Composition;
using System.Text;

namespace Export
{
    [Export(typeof(IQuizExporter))]
    [ExportMetadata("Format", "Csv")]
    public class CsvQuizExporter : IQuizExporter
    {
        public string Format => "Csv";
        public string FileExtension => "csv";
        public string ContentType => "text/csv";    
        public ExportFileResultDto Export(Quiz quiz)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Question");

            foreach (var question in quiz.Questions)
            {
                sb.AppendLine($"{question.Text.Replace("\"", "\"\"")}");
            }

            var utf8 = new UTF8Encoding(true);
            return new ExportFileResultDto { FileName = $"{quiz.Title}.{FileExtension}", ContentType = ContentType, FileContent = utf8.GetBytes(sb.ToString()) };            
        }        
    }
}
