// Importe les namespaces pour accéder aux classes du projet
using EmailService;
using EmailService.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Crée un hôte avec la configuration par défaut (appsettings.json, variables d'environnement)
IHost host = Host.CreateDefaultBuilder(args)
// Configure le service pour tourner comme service Windows avec le nom "EmailServiceGmail"
.UseWindowsService(options =>
{
    options.ServiceName = "EmailServiceGmail";
})
// Enregistre les services dans le conteneur d'injection de dépendances
.ConfigureServices((ctx, services) =>
{
    services.AddSingleton<IEmailService, SmtpEmailService>(); // Instance unique du service SMTP
    services.AddHostedService<Worker>();                      // Worker exécuté en arrière-plan
})
// Configure le logging : ajoute les logs dans le journal d'événements Windows
.ConfigureLogging(logging =>
{
    logging.AddEventLog(settings =>
    {
        settings.SourceName = "EmailServiceGmail";
    });
})
.Build();   // Construit l'hôte (valide la configuration)

await host.RunAsync();  // Lance l'hôte et attend l'arrêt du service