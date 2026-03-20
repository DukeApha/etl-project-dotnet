using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TLProject.Application.Interfaces;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TLProject.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;
using TLProject.Infrastructure.Extractors;


namespace TLProject.Infrastructure.Extractors
{
    public class ApiExtractor : IExtractor
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiExtractor> _logger;

        public ApiExtractor(HttpClient httpClient, ILogger<ApiExtractor> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task ExtractAsync()
        {
            _logger.LogInformation("Iniciando extracción desde API...");

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/comments");

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonSerializer.Deserialize<List<ApiComment>>(json);

                foreach (var item in data.Take(5)) // limitamos para no llenar consola
                {
                    _logger.LogInformation($"Nombre: {item.name}, Email: {item.email}");
                }

                stopwatch.Stop();
                _logger.LogInformation($"Extracción API completada en {stopwatch.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en API: {ex.Message}");
            }

        }
    }
}
