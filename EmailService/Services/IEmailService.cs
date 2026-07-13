using EmailService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services
{
    // Interface définissant le contrat du service d'envoi d'emails
    public interface IEmailService
    {
        // Envoie un seul email et retourne true si réussi, false sinon
        Task<bool> EnvoyerAsync(
        EmailMessage message,
        CancellationToken ct = default);

        // Envoie une liste d'emails et retourne true si tous réussis
        Task<bool> EnvoyerAuxMultiplesAsync(
        List<EmailMessage> messages,
        CancellationToken ct = default);
    }
}

