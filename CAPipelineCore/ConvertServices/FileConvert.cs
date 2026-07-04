using System.Data.SQLite;

namespace CAPipelineCore.ConverServices;

public class FileConvertService
{
    public string? ConvertToSQLite(string? filePath, string? fileName, bool overwriteFile = false, bool deleteSourceFile = false)
    {
        // Implementation for converting file to SQLite
        return null;
    }
    
    public string? ConvertToCSV(string? filePath, string? newFileName = null, bool overwriteFile = false, bool deleteSourceFile = false)
    {
        // Implementation for converting file to CSV
        return null;
    }

    public string? ConvertToXls(string? filePath = null, string? newFileName = null, bool overwriteFile = false, bool deleteSourceFile = false)
    {
        // Implementation for converting file to xls
        return null;
    }
}