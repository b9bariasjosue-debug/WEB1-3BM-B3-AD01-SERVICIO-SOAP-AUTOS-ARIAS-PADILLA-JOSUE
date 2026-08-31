using AutosSOAP.Services;
using AutosSOAP.Data;
using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// CONEXIÓN A SQL SERVER
// ======================================================

builder.Services.AddDbContext<AutosDBContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AutosConnection")
    )
);

// ======================================================
// SERVICIO DE AUTOS
// ======================================================

builder.Services.AddScoped<AutoService>();

// ======================================================
// COREWCF
// ======================================================

builder.Services
    .AddServiceModelServices()
    .AddServiceModelMetadata();

builder.Services.AddSingleton<IServiceBehavior,
    UseRequestHeadersForMetadataAddressBehavior>();

// ======================================================
// KESTREL
// ======================================================

builder.WebHost.ConfigureKestrel(options =>
{
    options.AllowSynchronousIO = true;
});

var app = builder.Build();

// ======================================================
// SERVICIO SOAP
// ======================================================

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder
        .AddService<AutoService>()
        .AddServiceEndpoint<AutoService, IAutoService>(
            new BasicHttpBinding(),
            "/AutoService.svc"
        );
});

// ======================================================
// WSDL
// ======================================================

var metadataBehavior =
    app.Services.GetRequiredService<ServiceMetadataBehavior>();

metadataBehavior.HttpGetEnabled = true;

// ======================================================
// RUTA PRINCIPAL DE PRUEBA
// ======================================================

app.MapGet("/", () =>
    "Servicio SOAP funcionando correctamente");

app.Run();