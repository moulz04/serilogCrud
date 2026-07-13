using System.Collections.Generic;

namespace CrudSerielog.models
{
    /// <summary>
    /// Modèle représentant un email à envoyer.
    /// Utilisé par le dépôt dans la file d'attente (JSON)
    /// et désérialisé par le service EmailService pour l'envoi SMTP.
    /// </summary>
    public class EmailMessage
    {
        /// <summary>Adresse email du destinataire.</summary>
        public string Destinataire { get; set; } = string.Empty;
        /// <summary>Nom du destinataire (optionnel).</summary>
        public string NomDestinataire { get; set; } = string.Empty;
        /// <summary>Sujet de l'email.</summary>
        public string Sujet { get; set; } = string.Empty;
        /// <summary>Corps de l'email (texte ou HTML selon EstHtml).</summary>
        public string Corps { get; set; } = string.Empty;
        /// <summary>Indique si le corps est au format HTML.</summary>
        public bool EstHtml { get; set; } = false;
        /// <summary>Liste de chemins de fichiers joints (optionnel).</summary>
        public List<string> PiecesJointes { get; set; } = new();
    }
}
