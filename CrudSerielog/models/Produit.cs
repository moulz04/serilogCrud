using System;
using Newtonsoft.Json;

namespace CrudSerielog.models
{
    /// <summary>
    /// Modèle représentant un produit.
    /// Les attributs JsonProperty définissent le mapping
    /// avec les clés JSON retournées par l'API PHP.
    /// </summary>
    public class Produit
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("nom")]
        public string Nom { get; set; }

        [JsonProperty("prix")]
        public decimal Prix { get; set; }

        [JsonProperty("quantite")]
        public int Quantite { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
