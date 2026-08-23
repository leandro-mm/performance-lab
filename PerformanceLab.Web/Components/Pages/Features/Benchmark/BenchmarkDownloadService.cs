public class BenchmarkDownloadService : IBenchmarkDownloadService
{
    private readonly string _reportPath;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;

    public BenchmarkDownloadService(IWebHostEnvironment env, IConfiguration configuration)
    {
        _env = env;
        _configuration = configuration;

        // Caminho relativo a partir da raiz do projeto
        var relativePath = _configuration["BenchmarkSettings:ReportPath"]
                 ?? @"BenchmarkDotNet.Artifacts\results\PerformanceLab.Benchmark.Classes.StringProcessingBenchmark-report.html";
        // Combina com o diretório raiz do projeto
        _reportPath = Path.Combine(_env.ContentRootPath, relativePath);
    }
    public async Task<byte[]> GetBenchmarkHtmlReportAsync()
    {
        if (!File.Exists(_reportPath))
        {
            throw new FileNotFoundException($"Arquivo de relatório não encontrado: {_reportPath}");
        }
        return await File.ReadAllBytesAsync(_reportPath);
    }

    public string GetDefaultFileName()
    {
        return $"BenchmarkReport_{DateTime.Now:yyyyMMdd_HHmmss}.html";
    }

    public bool FileExists()
    {
        return File.Exists(_reportPath);
    }

    public FileInfo GetFileInfo()
    {
        return new FileInfo(_reportPath);
    }

    public string GetReportPath()
    {
        return _reportPath;
    }
}