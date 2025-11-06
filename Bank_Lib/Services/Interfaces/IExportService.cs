namespace Bank_Lib.Services.Interfaces
{
    public interface IExportService
    {
        void ExportAll(string format, string path);
    }
}