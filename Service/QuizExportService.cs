using Contract.Services;
using System.Composition.Hosting;
using System.Reflection;
using System.Composition;
using Model.Entities;
using Contract.Exporter;
using Contract.DTOs;


namespace Service
{
    public class QuizExportService : IQuizExportService
    {
        private readonly CompositionHost _container;

        public QuizExportService()
        {
            var pluginPath = Path.Combine(AppContext.BaseDirectory, "Plugins");
            if(!Directory.Exists(pluginPath))
            {
                Directory.CreateDirectory(pluginPath);
            }

            var assemblies = Directory.GetFiles(pluginPath, "*.dll").Select(Assembly.LoadFrom);
            _container = new ContainerConfiguration().WithAssemblies(assemblies).CreateContainer();
        }

        public ExportFileResultDto Export(Quiz quiz, string format)
        {
            var exporter = _container.GetExports<Lazy<IQuizExporter, IDictionary<string, object>>>()
                .FirstOrDefault(e => e.Metadata["Format"].ToString()
                .Equals(format, StringComparison.OrdinalIgnoreCase))?.Value;

            if (exporter == null)
            {
                throw new Exception($"No exporter found for format '{format}'");
            }
            
            return exporter.Export(quiz);
        }

        public IEnumerable<string> GetAvailableFormats()
        {
            return _container.GetExports<Lazy<IQuizExporter, IDictionary<string, object>>>()
                .Select(e => e.Metadata["Format"].ToString());
        }

    }
}
