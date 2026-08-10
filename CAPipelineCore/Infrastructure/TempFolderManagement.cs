namespace CAPipelineCore.Infrastructure.TempFolderManagement;

public class TempFolderManagement : IDisposable
{
    private bool _disposed = false;
    private string _tempFolderPath = string.Empty;
    public void Dispose()
    {
        if (this._disposed)
        {
            return;
        }

        this.DeleteTempFolder();
    }

    /// <summary>
    /// Create a temporary folder for performing operations.
    /// </summary>
    public void CreateTempFolder()
    {
        if (string.IsNullOrEmpty(this._tempFolderPath) || Directory.Exists(this._tempFolderPath))
        {
            return;
        }

        string folderPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(folderPath);

        this._tempFolderPath = folderPath;
    }

    /// <summary>
    /// Delete temporary folder of temporary operations
    /// </summary>
    public void DeleteTempFolder()
    {
        if(!Directory.Exists(this._tempFolderPath))
        {
            return;
        }

        Directory.Delete(this._tempFolderPath);
    }
}