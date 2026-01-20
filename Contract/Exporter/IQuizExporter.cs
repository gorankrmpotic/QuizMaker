using Contract.DTOs;
using Model.Entities;

namespace Contract.Exporter
{
    public interface IQuizExporter
    {
        string Format { get; }
        string FileExtension { get; }
        string ContentType { get; }
        ExportFileResultDto Export(Quiz quiz);        
    }
}
