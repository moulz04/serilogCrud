using EmailService.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services
{
    // Implémentation de IEmailService utilisant MailKit pour envoyer des emails via SMTP Gmail
    public class SmtpEmailService : IEmailService
    {
        // Logger pour enregistrer les succès/échecs d'envoi
        private readonly ILogger<SmtpEmailService> _logger;
        // Configuration lue depuis appsettings.json
        private readonly IConfiguration _config;

        // Propriétés qui lisent la configuration SMTP depuis la section "EmailSettings"
        private string SmtpHost => _config["EmailSettings:SmtpHost"]!;
        private int SmtpPort => _config.GetValue<int>("EmailSettings:SmtpPort");
        private string SenderEmail => _config["EmailSettings:SenderEmail"]!;
        private string SenderName => _config["EmailSettings:SenderName"]!;
        private string AppPassword => _config["EmailSettings:AppPassword"]!;

        // Constructeur : reçoit le logger et la configuration via injection de dépendances
        public SmtpEmailService(
            ILogger<SmtpEmailService> logger, IConfiguration config)
        { _logger = logger; _config = config; }

        // Envoie un seul email, retourne true si réussi, false en cas d'erreur
        public async Task<bool> EnvoyerAsync(
            EmailMessage message, CancellationToken ct = default)
        {
            try
            {
                // Construit le message MIME à partir du modèle EmailMessage
                var mime = ConstruireMimeMessage(message);
                using var client = new SmtpClient();

                // Connexion au serveur SMTP Gmail avec STARTTLS (port 587)
                await client.ConnectAsync(
                    SmtpHost, SmtpPort,
                    SecureSocketOptions.StartTls, ct);

                // Authentification avec le mot de passe d'application Gmail
                await client.AuthenticateAsync(
                    SenderEmail, AppPassword, ct);

                // Envoi effectif du message
                await client.SendAsync(mime, ct);
                await client.DisconnectAsync(true, ct);

                _logger.LogInformation(
                    "Email envoye a {Dest} | Sujet: {Sujet}",
                    message.Destinataire, message.Sujet);
                return true;
            }
            catch (Exception ex)
            {
                // Log l'erreur sans la propager (ne pas bloquer le service)
                _logger.LogError(ex,
                    "Echec envoi a {Dest}", message.Destinataire);
                return false;
            }
        }

        // Envoie une liste d'emails en réutilisant la même connexion SMTP
        public async Task<bool> EnvoyerAuxMultiplesAsync(
            List<EmailMessage> messages, CancellationToken ct = default)
        {
            // Ouvre une seule connexion pour tout le lot
            using var client = new SmtpClient();
            await client.ConnectAsync(
                SmtpHost, SmtpPort,
                SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(SenderEmail, AppPassword, ct);

            int succes = 0;
            foreach (var msg in messages)
            {
                if (ct.IsCancellationRequested) break;
                try
                {
                    await client.SendAsync(ConstruireMimeMessage(msg), ct);
                    succes++;
                    await Task.Delay(500, ct); // Pause de 500ms pour éviter d'être marqué comme spam
                }
                catch (Exception ex)
                { _logger.LogError(ex, "Echec {Dest}", msg.Destinataire); }
            }

            await client.DisconnectAsync(true, ct);
            _logger.LogInformation(
                "{Ok}/{Total} emails envoyes", succes, messages.Count);
            // Retourne true seulement si TOUS les emails ont été envoyés
            return succes == messages.Count;
        }

        // Construit un objet MimeMessage (MailKit) à partir du modèle EmailMessage
        private MimeMessage ConstruireMimeMessage(EmailMessage msg)
        {
            var mime = new MimeMessage();
            // Expéditeur (nom + adresse configurés dans appsettings.json)
            mime.From.Add(new MailboxAddress(SenderName, SenderEmail));
            // Destinataire
            mime.To.Add(
                new MailboxAddress(msg.NomDestinataire, msg.Destinataire));
            mime.Subject = msg.Sujet;

            // Corps du message : texte brut ou HTML selon le booléen EstHtml
            var builder = new BodyBuilder();
            if (msg.EstHtml) builder.HtmlBody = msg.Corps;
            else builder.TextBody = msg.Corps;

            // Ajoute les pièces jointes si les fichiers existent
            foreach (var pj in msg.PiecesJointes)
                if (File.Exists(pj)) builder.Attachments.Add(pj);

            mime.Body = builder.ToMessageBody();
            return mime;
        }
    }
}
