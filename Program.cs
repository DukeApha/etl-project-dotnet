using TLProject;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TLProject.Application.Interfaces;
using TLProject.Application.Services;
using TLProject.Infrastructure.Extractors;
using TLProject.Infrastructure.Data;



var builder = Host.CreateApplicationBuilder(args);

// Extractores
builder.Services.AddScoped<IExtractor, CsvExtractor>();
builder.Services.AddScoped<IExtractor, DatabaseExtractor>();
builder.Services.AddHttpClient<IExtractor, ApiExtractor>(); // 👈 FIX

// Orquestador
builder.Services.AddScoped<ExtractionOrchestrator>();

// Worker
builder.Services.AddHostedService<Worker>();

//Registrar DataLoader
builder.Services.AddScoped<DataLoader>();

var host = builder.Build();
host.Run();