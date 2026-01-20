using Contract.DTOs;
using Model.Entities;

namespace Contract.Services
{
    public interface IQuizExportService
    {
        ExportFileResultDto Export(Quiz quiz, string format);
        IEnumerable<string> GetAvailableFormats();
    }
}
