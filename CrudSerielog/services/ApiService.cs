using CrudSerielog.models;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace CrudSerielog.services
{
    /// <summary>
    /// Service API qui communique avec l'API REST PHP
    /// pour les opérations CRUD sur les produits.
    /// </summary>
    public class ApiService
    {
        private readonly HttpClient _client;
        private readonly string BaseUrl;

        public ApiService()
        {
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(30);
            BaseUrl = System.Configuration.ConfigurationManager.AppSettings["ApiBaseUrl"] 
                      ?? "http://localhost/ApiProduit-main/produits.php";
            Log.Debug("ApiService initialisé — BaseUrl: {BaseUrl}", BaseUrl);
        }

        /// <summary>
        /// Récupère la liste complète des produits (GET).
        /// </summary>
        public async Task<List<Produit>> GetAllAsync()
        {
            Log.Information("GET tous les produits");
            try
            {
                var response = await _client.GetStringAsync(BaseUrl);
                var produits = JsonConvert.DeserializeObject<List<Produit>>(response);
                Log.Information("{Count} produit(s) récupéré(s)", produits.Count);
                return produits;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur lors de GetAllAsync");
                throw;
            }
        }

        /// <summary>
        /// Crée un nouveau produit (POST).
        /// </summary>
        public async Task<bool> CreateAsync(Produit produit)
        {
            Log.Information("POST création: {@Produit}", produit);
            try
            {
                var json = JsonConvert.SerializeObject(produit);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _client.PostAsync(BaseUrl, content);
                if (response.IsSuccessStatusCode)
                    Log.Information("Produit créé avec succès");
                else
                    Log.Warning("Création échouée — StatusCode: {Code}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur CreateAsync");
                throw;
            }
        }

        /// <summary>
        /// Met à jour un produit existant (PUT).
        /// </summary>
        public async Task<bool> UpdateAsync(Produit produit)
        {
            Log.Information("PUT modification: {@Produit}", produit);
            try
            {
                var json = JsonConvert.SerializeObject(produit);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var url = $"{BaseUrl}?id={produit.Id}";
                var response = await _client.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                    Log.Information("Produit {Id} mis à jour avec succès", produit.Id);
                else
                    Log.Warning("Modification échouée — StatusCode: {Code}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur UpdateAsync");
                throw;
            }
        }

        /// <summary>
        /// Supprime un produit par son ID (DELETE).
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            Log.Information("DELETE produit id={Id}", id);
            try
            {
                var url = $"{BaseUrl}?id={id}";
                var response = await _client.DeleteAsync(url);
                if (response.IsSuccessStatusCode)
                    Log.Information("Produit {Id} supprimé avec succès", id);
                else
                    Log.Warning("Suppression échouée — StatusCode: {Code}", response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur DeleteAsync");
                throw;
            }
        }
    }
}
