using TLProject.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace TLProject
{
  
    public class Worker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var orchestrator = scope.ServiceProvider.GetRequiredService<ExtractionOrchestrator>();

                await orchestrator.RunAsync();
            }
        }
    }
}
