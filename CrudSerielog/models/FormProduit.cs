using CrudSerielog.Models;
using CrudSerielog.services;
using Newtonsoft.Json;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CrudSerielog.models
{
    public partial class FormProduit : Form
    {
        // Service HTTP pour les appels CRUD vers l'API PHP
        private readonly ApiService _api = new ApiService();

        // Produit actuellement sélectionné dans le DataGridView (null si aucun)
        private Produit _produitCourant;

        public FormProduit()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Charge tous les produits depuis l'API et les affiche dans le DataGridView.
        /// </summary>
        public async Task ChargerProduits()
        {
            try
            {
                var produits = await _api.GetAllAsync();
                dgProduit.DataSource = produits;
                dgProduit.ClearSelection();
                dgProduit.CurrentCell = null; // évite que CurrentRow pointe encore sur la ligne 0
                Vider();

                Log.Information("{Count} produit(s) charge(s) dans le DataGridView", produits.Count);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur lors du chargement des produits");
                MessageBox.Show("Erreur lors du chargement des produits : " + ex.Message, "Erreur");
            }
        }

        // Événement déclenché au chargement du formulaire
        private async void produits_Load(object sender, EventArgs e)
        {
            await ChargerProduits();
           // Vider();
        }

        /// <summary>
        /// Vide les champs de saisie et réinitialise le produit courant.
        /// </summary>
        public void Vider()
        {
            txtNom.Text = string.Empty;
            txtPrix.Text = string.Empty;
            txtQuantite.Text = string.Empty;
            _produitCourant = null;
        }

        /// <summary>
        /// Lorsque l'utilisateur sélectionne une ligne dans le DataGridView,
        /// on remplit les champs de saisie avec les valeurs du produit sélectionné.
        /// </summary>
        private void dgProduit_SelectionChanged(object sender, EventArgs e)
        {
            if (dgProduit.CurrentRow?.DataBoundItem is Produit p)
            {
                _produitCourant = p;
                txtNom.Text = p.Nom;
                txtPrix.Text = p.Prix.ToString();
                txtQuantite.Text = p.Quantite.ToString();
                Log.Debug("Produit sélectionné: {Id} — {Nom}", p.Id, p.Nom);
            }
        }

        /// <summary>
        /// Ajoute un nouveau produit (CREATE).
        /// Après l'ajout réussi, dépose un email dans la file d'attente,
        /// vide les champs et recharge la liste.
        /// </summary>
        private async void btnAjouter_Click(object sender, EventArgs e)
        {
            Log.Information("Action: Ajouter produit — Nom={Nom}", txtNom.Text);
            if (!ValiderChamps()) return;

            var p = new Produit
            {
                Nom = txtNom.Text.Trim(),
                Prix = decimal.Parse(txtPrix.Text),
                Quantite = int.Parse(txtQuantite.Text)
            };

            try
            {
                bool succes = await _api.CreateAsync(p);
                if (succes)
                {
                    Log.Information("Produit ajouté: {@Produit}", p);
                    MessageBox.Show("Produit ajouté !");

                    // Dépôt d'un email de notification dans la file d'attente
                    var msg = new EmailMessage
                    {
                        Destinataire = "dioummouhamadoufadilou@gmail.com",
                        Sujet = $"Nouveau produit : {p.Nom}",
                        Corps = $"<p>Produit <b>{p.Nom}</b> ajouté</p><p>Prix : {p.Prix} frcs | Qté : {p.Quantite}</p>",
                        EstHtml = true
                    };
                    await DeposerFichierEmailAsync(msg);

                    Vider();
                    await ChargerProduits();
                }
                else
                {
                    MessageBox.Show("Échec de l'ajout du produit.", "Erreur");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Échec de l'ajout du produit");
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        /// <summary>
        /// Met à jour le produit sélectionné (UPDATE).
        /// Envoie une requête PUT avec les champs modifiés.
        /// </summary>
        private async void btnModifier_Click(object sender, EventArgs e)
        {
            if (_produitCourant == null)
            {
                MessageBox.Show("Veuillez sélectionner un produit à modifier.", "Information");
                return;
            }
            if (!ValiderChamps()) return;

            _produitCourant.Nom = txtNom.Text.Trim();
            _produitCourant.Prix = decimal.Parse(txtPrix.Text);
            _produitCourant.Quantite = int.Parse(txtQuantite.Text);

            Log.Information("Action: Modifier produit {Id} — {@Produit}", _produitCourant.Id, _produitCourant);
            try
            {
                bool succes = await _api.UpdateAsync(_produitCourant);
                if (succes)
                {
                    Log.Information("Produit {Id} modifié avec succès", _produitCourant.Id);
                    MessageBox.Show("Produit modifié !");
                    Vider();
                    await ChargerProduits();
                }
                else
                {
                    MessageBox.Show("Échec de la modification.", "Erreur");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Échec de la modification du produit {Id}", _produitCourant.Id);
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        /// <summary>
        /// Supprime le produit sélectionné (DELETE).
        /// Demande une confirmation avant de supprimer.
        /// </summary>
        private async void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_produitCourant == null)
            {
                MessageBox.Show("Veuillez sélectionner un produit à supprimer.", "Information");
                return;
            }

            var confirm = MessageBox.Show(
                $"Voulez-vous vraiment supprimer le produit \"{_produitCourant.Nom}\" ?",
                "Confirmation de suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            int id = _produitCourant.Id;
            Log.Information("Action: Supprimer produit {Id} — {Nom}", id, _produitCourant.Nom);
            try
            {
                bool succes = await _api.DeleteAsync(id);
                if (succes)
                {
                    Log.Information("Produit {Id} supprimé avec succès", id);
                    MessageBox.Show("Produit supprimé !");
                    Vider();
                    await ChargerProduits();
                }
                else
                {
                    MessageBox.Show("Échec de la suppression.", "Erreur");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Échec de la suppression du produit {Id}", id);
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        /// <summary>
        /// Dépose un fichier JSON représentant un email dans le dossier
        /// de file d'attente du service EmailService.
        /// Le service de fond (Worker Service) lira ce fichier et l'enverra par SMTP.
        /// </summary>
        private async Task DeposerFichierEmailAsync(EmailMessage email)
        {
            var queuePath = @"C:\Services\EmailService\Queue";
            try
            {
                Directory.CreateDirectory(queuePath);
                var json = JsonConvert.SerializeObject(email);
                var filePath = Path.Combine(queuePath, $"{Guid.NewGuid()}.json");
                // Utilisation de Task.Run car File.WriteAllTextAsync n'est pas
                // disponible en .NET Framework 4.8
                await Task.Run(() => File.WriteAllText(filePath, json));
                Log.Information("Email déposé dans la file: {File}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Erreur dépôt email dans la file");
            }
        }

        /// <summary>
        /// Valide que le champ Nom n'est pas vide et que le Prix est un nombre valide.
        /// </summary>
        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                Log.Warning("Validation échouée: champ Nom vide");
                MessageBox.Show("Le champ Nom est obligatoire.", "Validation");
                return false;
            }
            if (!decimal.TryParse(txtPrix.Text, out _))
            {
                Log.Warning("Validation échouée: prix invalide — valeur={V}", txtPrix.Text);
                MessageBox.Show("Le prix doit être un nombre valide.", "Validation");
                return false;
            }
            return true;
        }
    }
}
