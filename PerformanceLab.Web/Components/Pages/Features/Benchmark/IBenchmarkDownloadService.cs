public interface IBenchmarkDownloadService
{
    Task<byte[]> GetBenchmarkHtmlReportAsync();
    string GetDefaultFileName();
    bool FileExists();
    FileInfo GetFileInfo();
    string GetReportPath(); // Para debug
}