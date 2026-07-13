using System.Collections.Generic;

namespace CrudSerielog.Models
{
    
    public class EmailMessage
    {
        public string Destinataire { get; set; } = string.Empty;
        public string NomDestinataire { get; set; } = string.Empty;
        public string Sujet { get; set; } = string.Empty;
        public string Corps { get; set; } = string.Empty;
        public bool EstHtml { get; set; } = false;
        public List<string> PiecesJointes { get; set; } = new List<string>();
    }
}
