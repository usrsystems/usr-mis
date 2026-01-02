using Microsoft.Extensions.Options;

namespace USRImageMoverWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ImageWorkerSettings _settings;

        public Worker(ILogger<Worker> logger, IOptions<ImageWorkerSettings> options)
        {
            _logger = logger;
            _settings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ImageMoveWorker started at: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    foreach (var map in _settings.Mappings)
                    {
                        _logger.LogError($"Looping Files from {map.SourcePath} to {map.DestinationPath}");
                        ProcessFolder(map);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during image processing loop.");
                }

                await Task.Delay(TimeSpan.FromSeconds(_settings.IntervalSeconds), stoppingToken);
            }

            _logger.LogInformation("ImageMoveWorker stopped at: {time}", DateTimeOffset.Now);
        }
        private void ProcessFolder(FolderMapping mapping)
        {
            try
            {
                if (!Directory.Exists(mapping.SourcePath))
                {
                    _logger.LogWarning("Source folder missing: {src}", mapping.SourcePath);
                    return;
                }

                Directory.CreateDirectory(mapping.DestinationPath);
                var now = DateTime.UtcNow;

                var images = Directory.EnumerateFiles(mapping.SourcePath, "*.*", SearchOption.TopDirectoryOnly)
                 .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".wsq", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".fmr", StringComparison.OrdinalIgnoreCase)
                          || f.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
                 .Select(f => new FileInfo(f))
                 .OrderBy(f => f.CreationTimeUtc)  
                 .Take(500)
                 .Select(f => f.FullName)
                 .ToList();


                foreach (var file in images)
                {
                    try
                    {

                        var info = new FileInfo(file);

                        _logger.LogError($"File Name  {info.FullName} ");
                        
                        var ageSeconds = (now - info.LastWriteTimeUtc).TotalSeconds;

                        // Skip recent or locked files
                        if (ageSeconds < _settings.OnlyOlderThanSeconds)
                            continue;

                        if (!IsFileReady(file))
                        {
                            _logger.LogInformation("Skipping (locked or still being written): {file}", info.Name);
                            continue;
                        }

                        var destination = Path.Combine(mapping.DestinationPath, info.Name);

                        // If destination exists, delete it
                        if (File.Exists(destination))
                            File.Delete(destination);

                        // Copy file
                        File.Copy(file, destination, true);
                        _logger.LogInformation("Copied {file} -> {dest}", info.Name, mapping.DestinationPath);

                        // ✅ Verify destination copy before deleting source (optional cleanup)
                        if (File.Exists(destination))
                        {
                            var srcSize = new FileInfo(file).Length;
                            var dstSize = new FileInfo(destination).Length;

                            if (dstSize > 0 && dstSize == srcSize)
                            {
                                File.Delete(file);
                                _logger.LogInformation("Verified and deleted source: {file}", info.Name);
                            }
                            else
                            {
                                _logger.LogWarning("Copy incomplete (sizes differ). Keeping source: {file}", info.Name);
                            }
                        }
                        else
                        {
                            _logger.LogWarning("Destination file missing after copy. Keeping source: {file}", info.Name);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing file {file} from {src}", file, mapping.SourcePath);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing folder {src}", mapping.SourcePath);
            }
        }

        private bool IsFileReady(string filePath)
        {
            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    return stream.Length > 0;
                }
            }
            catch
            {
                return false; // locked or not ready
            }
        }
    }
}