using CsvHelper;
using System.Globalization;
using Microsoft.Extensions.Logging;
using TLProject.Domain.Entities;
using TLProject.Infrastructure.Data;
using TLProject.Application.Interfaces;
using TLProject.Infrastructure.Data;

namespace TLProject.Infrastructure.Extractors;

public class CsvExtractor : IExtractor
{
    private readonly ILogger<CsvExtractor> _logger;
    private readonly DataLoader _dataLoader;

    public CsvExtractor(ILogger<CsvExtractor> logger, DataLoader dataLoader)
    {
        _logger = logger;
        _dataLoader = dataLoader;
    }

    public async Task ExtractAsync()
    {
        _logger.LogInformation("Iniciando extracción desde CSV...");

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "encuestas.csv");

            using var reader = new StreamReader(path);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            var records = csv.GetRecords<Survey>().ToList();

            // 🔥 Guardar en STAGING
            await _dataLoader.SaveAsync(records, "csv_data.json");

            foreach (var record in records)
            {
                _logger.LogInformation($"Nombre: {record.Nombre}, Edad: {record.Edad}, Comentario: {record.Comentario}");
            }

            stopwatch.Stop();
            _logger.LogInformation($"Extracción CSV completada en {stopwatch.ElapsedMilliseconds} ms");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error en extracción CSV: {ex.Message}");
        }
    }
}