using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace TLProject.Infrastructure.Data
{
    public class DataLoader
{
    private readonly ILogger<DataLoader> _logger;

    public DataLoader(ILogger<DataLoader> logger)
    {
        _logger = logger;
    }

    public async Task SaveAsync<T>(List<T> data, string fileName)
    {
        try
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "Staging");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(filePath, json);

            _logger.LogInformation($"Datos guardados en staging: {filePath}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error guardando en staging: {ex.Message}");
        }
    }
}
}
