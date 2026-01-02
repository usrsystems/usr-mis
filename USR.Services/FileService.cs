namespace USR.Services;
public interface IFileService
{
    FileValidateModel CheckIfValidForUpload(IFormFile uploadedFile, int? allowedFileSize = 0);
    string ComputeHashSha1(string filename);
    string ComputeHashSha256(string filename);
    Task DeleteFileAsync(string filePath);
    string SanitizeFileName(string fileName);
    Task<bool> CompressFileAsync(string workingFolder, string originalFilename, string zipFilename, string password, string tempFolder);
    Task<string> SaveFileAsync(string path, string filename, IFormFile file);
    Task<string> SaveFileAsync(string path, string filename, byte[] fileData);
    Task<string> SaveFileAsync(byte[] image, string folderPathDir, string filename);
    Task<string> SaveFileAsync(string base64ImageString, string folderPathDir, string filename);
    Task SaveImageFileAsync(string base64ImageString, string filePath);
    Task<string> SaveFileAsync(string htmlString, string filePathName);
    Task<string> ReadFileAsBase64String(string? filepath);
}
public class FileService : IFileService
{

    private readonly ApplicationDbContext _context;

    private readonly IConfiguration _configuration;

    public FileService(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<string> SaveFileAsync(byte[] image, string folderPathDir, string filename)
    {
        try
        {


            if (!Directory.Exists(folderPathDir))
            {
                Directory.CreateDirectory(folderPathDir);
            }

            var newFile = Path.Combine(folderPathDir, $"{filename}");

            // Overwrite if file exists
            if (File.Exists(newFile))
                File.Delete(newFile);

            // Save the file
            await File.WriteAllBytesAsync(newFile, image);
            return newFile;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving rawImage: {ex.Message}");
            return string.Empty;
        }
    }



    public async Task<string> SaveFileAsync(string base64ImageString, string folderPathDir, string filename)
    {
        try
        {
            var image = Convert.FromBase64String(base64ImageString);

            if (!Directory.Exists(folderPathDir))
            {
                Directory.CreateDirectory(folderPathDir!);
            }

            var newFile = Path.Combine(folderPathDir, $"{filename}");

            // Overwrite if file exists
            if (File.Exists(newFile))
                File.Delete(newFile);

            await File.WriteAllBytesAsync(newFile, image);
            return filename;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving rawImage: {ex.Message}");
            return string.Empty;
        }
    }

    public async Task<string> ReadFileAsBase64String(string? filePath)
    {
        try
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }
            if (!File.Exists(filePath))
            {

                return string.Empty;
            }

            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            string base64String = Convert.ToBase64String(fileBytes);
            return base64String;
        }
        catch (Exception ex)
        {
            ElmahExtensions.RaiseError(ex);
            return string.Empty;
        }


    }


    private string GetContentType(string path)
    {
        var types = GetMimeTypes();
        var ext = Path.GetExtension(path).ToLowerInvariant();
        return types[ext];
    }

    private Dictionary<string, string> GetMimeTypes()
    {
        return new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".pdf", "application/pdf"},
                {".doc", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformatsofficedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".csv", "text/csv"}
            };
    }

    public string SanitizeFileName(string fileName)
    {
        string extension = Path.GetExtension(fileName);

        // Remove invalid characters
        string sanitizedFileName = Path.GetFileNameWithoutExtension(fileName)
            .Replace(" ", "_")
            .Replace("..", ".")
            .Replace("/", "")
            .Replace("\\", "")
            .Replace(":", "")
            .Replace("?", "")
            .Replace("*", "")
            .Replace("\"", "")
            .Replace("<", "")
            .Replace(">", "")
            .Replace("|", "")
            .Trim();

        // Reattach the extension and return the sanitized file name
        return sanitizedFileName + extension;

    }
    public FileValidateModel CheckIfValidForUpload(IFormFile file, int? allowedFileSize = 5)
    {
        var allowedExtensions = _configuration["DirectorySettings:AllowedFileExtensions"].Split(",");
        FileValidateModel retModel;
        allowedFileSize = allowedFileSize * 1024 * 1024;

        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(fileExtension))
        {
            retModel = new FileValidateModel
            {
                State = false,
                Reason = "Invalid file extension"
            };
            return retModel;
        }
        if (file.Length > allowedFileSize && allowedFileSize > 0)
        {
            retModel = new FileValidateModel
            {
                State = false,
                Reason = $"File size is too large. Maximum file size is {allowedFileSize / (1024 * 1024)}MB."
            };
            return retModel;
        }
        retModel = new FileValidateModel
        {
            State = true,
            Reason = "Success"
        };
        return retModel;


    }

    public async Task DeleteFileAsync(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
            }
        }
        catch (UnauthorizedAccessException e)
        {
            ElmahExtensions.RaiseError(e);
        }
        catch (IOException e)
        {
            ElmahExtensions.RaiseError(e);
        }
        catch (Exception e)
        {
            ElmahExtensions.RaiseError(e);
        }
    }

    public async Task<string> SaveFileAsync(string path, string filename, IFormFile file)
    {
        var filePath = Path.Combine(path, filename);
        try
        {
            var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
        }
        catch (Exception ex)
        {
            ElmahExtensions.RaiseError(ex);
        }
        return filePath;
    }
    public async Task<string> SaveFileAsync(string htmlString, string filePathName)
    {

        try
        {
            File.WriteAllText(filePathName, htmlString);
        }
        catch (Exception ex)
        {
            ElmahExtensions.RaiseError(ex);
        }
        return filePathName;
    }

    public async Task<string> SaveFileAsync(string path, string filename, byte[] fileData)
    {
        var filePath = Path.Combine(path, filename);
        try
        {
            File.WriteAllBytes(filePath, fileData);
        }
        catch (Exception ex)
        {
            ElmahExtensions.RaiseError(ex);
        }
        return filePath;
    }

    public async Task<bool> CompressFileAsync(string workingFolder, string originalFilename, string zipFilename, string password, string tempFolder)
    {
        bool isZipped;
        try
        {
            using (var archive = ZipFile.Open(Path.Combine(workingFolder, zipFilename), ZipArchiveMode.Create))
            {
                var entry = archive.CreateEntryFromFile(Path.Combine(workingFolder, originalFilename), Path.GetFileName(Path.Combine(workingFolder, originalFilename)));
                entry.ExtractToFile(tempFolder);
                using (var tempArchive = ZipFile.Open(tempFolder, ZipArchiveMode.Update))
                {
                    // tempArchive.Password = password; // set password
                }
                File.Move("tempfile", Path.Combine(workingFolder, zipFilename));
            }

            isZipped = true;
        }
        catch (Exception ex)
        {
            ElmahExtensions.RaiseError(ex);
            isZipped = false;
        }

        return isZipped;
    }

    public static string GenerateSHA256String(string inputString)
    {
        var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(inputString);
        var hash = sha256.ComputeHash(bytes);
        return GetStringFromHash(hash);
    }

    public static string GenerateSHA512String(string inputString)
    {
        var sha512 = SHA512.Create();
        var bytes = Encoding.UTF8.GetBytes(inputString);
        var hash = sha512.ComputeHash(bytes);
        return GetStringFromHash(hash);
    }

    public string ComputeHashSha1(string filename)
    {
        using var sha = SHA1.Create();
        using var stream = File.OpenRead(filename);
        return Encoding.Default.GetString(sha.ComputeHash(stream));
    }

    public string ComputeHashSha256(string filename)
    {
        using var sha = SHA256.Create();
        using var stream = File.OpenRead(filename);
        return Encoding.Default.GetString(sha.ComputeHash(stream));
    }

    public string GetChecksum(string file)
    {
        using var stream = File.OpenRead(file);
        var sha = new SHA256Managed();
        var checksum = sha.ComputeHash(stream);
        return BitConverter.ToString(checksum).Replace("-", string.Empty);
    }

    public string GetChecksumBuffered(Stream stream)
    {
        using (var bufferedStream = new BufferedStream(stream, 1024 * 32))
        {
            var sha = new SHA256Managed();
            var checksum = sha.ComputeHash(bufferedStream);
            return BitConverter.ToString(checksum).Replace("-", string.Empty);
        }
    }

    public string sha256(string randomString)
    {
        var crypt = new SHA256Managed();
        var hash = new StringBuilder();
        var crypto = crypt.ComputeHash(Encoding.UTF8.GetBytes(randomString));
        foreach (var theByte in crypto)
        {
            hash.Append(theByte.ToString("x2"));
        }

        return hash.ToString();
    }

    private static string GetStringFromHash(byte[] hash)
    {
        var result = new StringBuilder();
        for (var i = 0; i < hash.Length; i++)
        {
            result.Append(hash[i].ToString("X2"));
        }

        return result.ToString();
    }

    public async Task SaveImageFileAsync(string base64ImageString, string filePath)
    {
        try
        {
            var image = Convert.FromBase64String(base64ImageString);
         

            var folderPathDir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(folderPathDir))
            {
                Directory.CreateDirectory(folderPathDir!);
            }

           
            // Overwrite if file exists
            if (File.Exists(filePath))
                File.Delete(filePath);

            await File.WriteAllBytesAsync(filePath, image);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving rawImage: {ex.Message}");
        }
    }
}
