using EmailService.Models;
using EmailService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;

    public Worker(ILogger<Worker> logger,
        IEmailService emailService, IConfiguration config)
    {
        _logger = logger;
        _emailService = emailService;
        _config = config;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Service Email demarre a {T}", DateTime.Now);

        var queuePath = _config["ServiceSettings:QueuePath"]
            ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Queue");
        Directory.CreateDirectory(queuePath);
        _logger.LogInformation("Surveillance du dossier: {Path}", queuePath);

        var watcher = new FileSystemWatcher(queuePath, "*.json");
        watcher.EnableRaisingEvents = true;

        watcher.Created += async (s, e) =>
        {
            await Task.Delay(500, stoppingToken);
            try
            {
                var json = await File.ReadAllTextAsync(e.FullPath, stoppingToken);
                var msg = JsonConvert.DeserializeObject<EmailMessage>(json);
                if (msg != null)
                {
                    _logger.LogInformation(
                        "Nouveau message en file d'attente: {Sujet}", msg.Sujet);
                    await EnvoyerAvecRetryAsync(msg, stoppingToken);
                }
                File.Delete(e.FullPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Erreur traitement fichier {Fichier}", e.Name);
            }
        };

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task<bool> EnvoyerAvecRetryAsync(
        EmailMessage msg, CancellationToken ct)
    {
        int[] delays = { 5, 15, 30 };
        for (int i = 0; i < delays.Length; i++)
        {
            if (await _emailService.EnvoyerAsync(msg, ct)) return true;
            if (i < delays.Length - 1)
            {
                _logger.LogWarning(
                    "Retry dans {s}s...", delays[i]);
                await Task.Delay(delays[i] * 1000, ct);
            }
        }
        _logger.LogError("Echec apres 3 tentatives : {Dest}",
            msg.Destinataire);
        return false;
    }

    public override async Task StopAsync(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Service Email arrete a {T}", DateTime.Now);
        await base.StopAsync(cancellationToken);
    }
}