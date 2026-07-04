using System.Text.Json.Serialization;

namespace CAPipelineCore.AppSettings
{
    public class AppSettings
    {
        #region 
        private string _ftpUserName = "anonymous";
        private Uri _ftpHost = new Uri("ftp.mtps.gov.br");
        private string _ftpFileName = "tgg_export_caepi";
        private string _remoteDirectory = "/portal/fiscalizacao/seguranca-e-saude-no-trabalho/caepi/";
        private char _txtFileConvertDelimiter = '|';
        private char _csvFileConvertDelimiter = ',';
        private char _xlsFileConvertDelimiter = ';';
        #endregion

        [JsonPropertyName("ftpUserName")]
        //FTP server host
        private string FtpUserName
        {
            get => this._ftpUserName;
            set => this._ftpUserName = value.Trim() ?? "anonymous";
        }

        [JsonPropertyName("ftpHost")]
        /// <summary>
        /// Username for logging into the FTP server; if no username is provided, the user "anonymous" will be used.
        /// </summary>
        private string FtpHost
        {
            get => this._ftpHost.AbsoluteUri;
            set => this._ftpHost = new Uri(value.Trim() ?? throw new ArgumentNullException(nameof(value), "FTP host cannot be null."));
        }
        
        [JsonPropertyName("ftpFileName")]
        /// <summary>
        /// Name of the file you wish to download from the FTP server
        /// </summary>
        private string FtpFileName
        {
            get => this._ftpFileName;
            set => this._ftpFileName = value.Trim() ?? throw new ArgumentNullException(nameof(value), "FTP file name cannot be null.");
        }

        [JsonPropertyName("ftpRemoteDirectory")]
        /// <summary>
        /// Folder where the file is located
        /// </summary>
        private string RemoteDirectory
        {
            get => this._remoteDirectory;
            set
            {
                //Throws an exception if the specified directory is an empty or null value or contains invalid characters
                if (string.IsNullOrEmpty(value.Trim()))
                {
                    throw new ArgumentNullException("Remote directory cannot be null.");
                }

                if (value.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                {
                    throw new ArgumentException("Remote directory cannot have invalid chars.");
                }

                this._remoteDirectory = value;
            }
        }

        [JsonPropertyName("txtFileConvertDelimiter")]
        /// <summary>
        /// Delimiter for converting a text file to other formats and vice versa
        /// </summary>
        private char TxtFileConvertDelimiter
        {
            get => this._txtFileConvertDelimiter;
            set => this._txtFileConvertDelimiter = (char.IsWhiteSpace(value))? throw new ArgumentNullException("Text file convert delimiter cannot be white space.") : value;
        }

        [JsonPropertyName("csvFileConvertDelimiter")]
        /// <summary>
        /// Delimiter for converting a csv file to other formats and vice versa
        /// </summary>
        private char CsvFileConvertDelimiter
        {
            get => this._csvFileConvertDelimiter;
            set => this._csvFileConvertDelimiter = (char.IsWhiteSpace(value))? throw new ArgumentNullException("CSV file convert delimiter cannot be white space.") : value;
        }

        [JsonPropertyName("xlsFileConvertDelimiter")]
        /// <summary>
        /// Delimiter for converting a xls file to other formats and vice versa
        /// </summary>
        private char XlsFileConvertDelimiter
        {
            get => this._xlsFileConvertDelimiter;
            set => this._xlsFileConvertDelimiter = (char.IsWhiteSpace(value))? throw new ArgumentNullException("CSV file convert delimiter cannot be white space.") : value;
        }

    }
}