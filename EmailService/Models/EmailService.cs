using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailService.Models
{
    // Modèle représentant un email à envoyer
    public class EmailMessage
    {
        // Adresse email du destinataire (obligatoire)
        public string Destinataire { get; set; } = string.Empty;

        // Nom du destinataire (optionnel, pour personnaliser le message)
        public string NomDestinataire { get; set; } = string.Empty;

        // Sujet de l'email
        public string Sujet { get; set; } = string.Empty;

        // Corps du message (texte brut ou HTML selon EstHtml)
        public string Corps { get; set; } = string.Empty;

        // True si le corps est en HTML, False pour texte brut
        public bool EstHtml { get; set; } = false;

        // Liste de chemins de fichiers à joindre à l'email
        public List<string> PiecesJointes { get; set; } = new();
    }
}
