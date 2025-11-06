namespace Bank_Lib.Services.Interfaces
{
    public interface IImportService
    {
        void Import(string filePath);

        void SetFormat(string format);
    }
}