using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TLProject.Application.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TLProject.Infrastructure.Data;

namespace TLProject.Infrastructure.Extractors
{
    public class DatabaseExtractor : IExtractor
    {
        private readonly IConfiguration _config;
        private readonly ILogger<DatabaseExtractor> _logger;

        public DatabaseExtractor(IConfiguration config, ILogger<DatabaseExtractor> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task ExtractAsync()
        {
            _logger.LogInformation("Iniciando extracción desde Base de Datos...");

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var connectionString = _config.GetConnectionString("DefaultConnection");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    string query = "SELECT Nombre, Comentario, Fecha FROM Reseñas";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string nombre = reader.GetString(0);
                            string comentario = reader.GetString(1);
                            DateTime fecha = reader.GetDateTime(2);

                            _logger.LogInformation($"Nombre: {nombre}, Comentario: {comentario}, Fecha: {fecha}");
                        }
                    }
                }

                stopwatch.Stop();
                _logger.LogInformation($"Extracción BD completada en {stopwatch.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en extracción BD: {ex.Message}");
            }
        }
    }
}
