using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Humanizer;
using Microsoft.EntityFrameworkCore;
using Models;

namespace LettreDeChange
{
    public partial class ListePoliceNonPayee : Form
    {
        private string dateEcheance = "";
        private string datePlice = "";
        private string montantChiffre = "";
        private string nomTireur = "Borcheni Hana";
        private string rib = "";
        private string lieu = "";
        private string nomBanque = "";
        private string nomClient = "";
        private string montantLettre = "";

        PrintDocument printDoc = new PrintDocument();

        public ListePoliceNonPayee()
        {
            InitializeComponent();
            loadListePoliceNonPayee();
            printDoc.PrintPage += PrintDoc_PrintPage;
            dgvEcheance.ReadOnly = false; // Important
            dgvEcheance.EditMode = DataGridViewEditMode.EditOnEnter; // Ou EditOnKeystroke
            dgvEcheance.AllowUserToAddRows = false;
        }

        public void loadListePoliceNonPayee()
        {
            dgvClient.ReadOnly = false; // Important
            dgvClient.EditMode = DataGridViewEditMode.EditOnEnter; // Ou EditOnKeystroke
            dgvClient.AllowUserToAddRows = false;

            ApplicationDbContext dbContext = new ApplicationDbContext();
            var polices = dbContext.Polices.Include(p => p.Client).ToList();
            dgvClient.Rows.Clear(); // Nettoyer si déjà des données


            foreach (var police in polices)
            {
                if (police.Etat == "Non Payée")
                {
                    dgvClient.Rows.Add(
                        police.IdPol,
                        police.Client.CodeSocitaire, // CIN du client
                        police.Client.NomPren,
                        police.DateRes,
                        police.MontTot,
                        police.Lieu,
                        police.NbMois
                    );
                }
            }
        }


        private void dgvClient_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnImp.Visible = true;
            if (e.RowIndex >= 0) // Pour ignorer l'en-tête
            {
                // Récupérer l'ID de la police à partir de la ligne sélectionnée
                int idPolice = Convert.ToInt32(dgvClient.Rows[e.RowIndex].Cells[0].Value);
                dgvEcheance.ReadOnly = false; // Important
                dgvEcheance.EditMode = DataGridViewEditMode.EditOnEnter; // Ou EditOnKeystroke
                dgvEcheance.AllowUserToAddRows = false;
                // Charger les échéances associées à cette police
                using (ApplicationDbContext dbContext = new ApplicationDbContext())
                {
                    var echeances = dbContext.Echeances
                        .Where(ech => ech.PoliceId == idPolice)
                        .ToList();

                    // Option 1 : Afficher dans un autre DataGridView
                    dgvEcheance.Rows.Clear();
                    foreach (var ech in echeances)
                    {
                        dgvEcheance.Rows.Add(
                            ech.IdEch,
                            ech.DateEch,
                            ech.Montant,
                            ech.Etat
                            // Ajoute d'autres champs si nécessaires
                        );
                    }
                }
            }
        }


        private void police_click(object sender, EventArgs e)
        {
            AddPolice police = new AddPolice();
            police.ShowDialog(this);
        }

        private void client_click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.ShowDialog(this);
        }

        private void accueil_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.ShowDialog(this);
        }

        private void checkAll_CheckedChanged(object sender, EventArgs e)
        {
            bool toutCocher = true;

            // Si au moins une ligne est déjà cochée, on va décocher tout
            foreach (DataGridViewRow row in dgvEcheance.Rows)
            {
                if (Convert.ToBoolean(row.Cells["check"].Value) == true)
                {
                    toutCocher = false;
                    break;
                }
            }

            // Cocher ou décocher toutes les lignes
            foreach (DataGridViewRow row in dgvEcheance.Rows)
            {
                row.Cells["check"].Value = toutCocher;
            }
        }

        private void btnImp_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvEcheance.Rows)
            {
                if (!row.IsNewRow)
                {
                    bool estCoche = false;

                    // ✅ Vérification de la cellule "check"
                    if (row.Cells["check"]?.Value != null &&
                        bool.TryParse(row.Cells["check"].Value.ToString(), out bool result))
                    {
                        estCoche = result;
                    }

                    if (estCoche)
                    {
                        // 1️⃣ Récupération sécurisée de l'ID
                        if (!int.TryParse(row.Cells["Numero"]?.Value?.ToString(), out int idEch))
                        {
                            MessageBox.Show("ID échéance invalide.", "Erreur", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            continue;
                        }

                        using (var db = new ApplicationDbContext())
                        {
                            // 2️⃣ Charger avec les jointures nécessaires
                            var echeance = db.Echeances
                                .Include(e => e.Police)
                                .ThenInclude(p => p.Client)
                                .FirstOrDefault(e => e.IdEch == idEch);

                            if (echeance == null || echeance.Police == null || echeance.Police.Client == null)
                            {
                                MessageBox.Show($"Échéance {idEch} introuvable ou données incomplètes.", "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                continue;
                            }

                            // 3️⃣ Récupération des données avec précaution
                            var police = echeance.Police;
                            var client = police.Client;

                            dateEcheance = echeance.DateEch.ToString("dd/MM/yyyy");
                            datePlice = police.DateRes.ToString("dd/MM/yyyy");
                            montantChiffre = echeance.Montant.ToString("N3");
                            rib = client.NumRIP?.ToString() ?? "";
                            lieu = police.Lieu ?? "";
                            nomBanque = client.NomBanq ?? "";
                            nomClient = client.NomPren ?? "";
                            montantLettre = ConvertirMontantEnLettres(echeance.Montant);
                        }

                        try
                        {
                            // 4️⃣ Impression
                            printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                            printDoc.Print();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur lors de l'impression : " + ex.Message, "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            // 🖋️ Police et style
            using Font font = new Font("Arial", 10, FontStyle.Bold);
            Brush brush = Brushes.Black;
            var (codeEtab, codeAgence, numCompte, cle) = DecomposerRIB(rib);

            montantChiffre = "#" + montantChiffre + "#";
            // 🧾 Génération du montant en lettres (à partir de montantChiffre)
            // Convertir le montant chiffre en lettres ici si besoin

            // ✅ Impression sur papier lettre de change (coordonnées ajustables)
            g.DrawString(lieu ?? "", font, brush, new PointF(400, 39));

            g.DrawString(dateEcheance ?? "", font, brush, new PointF(280, 60));
            g.DrawString(datePlice ?? "", font, brush, new PointF(405, 60));

            g.DrawString(codeEtab, font, brush, new PointF(276, 95)); // Code étab.
            g.DrawString(codeAgence, font, brush, new PointF(310, 95)); // Code agence
            g.DrawString(numCompte, font, brush, new PointF(360, 95)); // Num compte
            g.DrawString(cle, font, brush, new PointF(530, 95)); // Clé

            // 🏦 Montant
            g.DrawString(montantChiffre ?? "", font, brush, new PointF(625, 93)); // Montant haut
            g.DrawString(montantChiffre ?? "", font, brush, new PointF(625, 153)); // Montant 2e bloc

            // ✍️ Montant en lettres
            g.DrawString(montantLettre ?? "", font, brush, new PointF(150, 185));

            // 👤 Nom du tiré (nom à l’ordre de)
            g.DrawString(nomTireur ?? "", font, brush, new PointF(320, 163));

            // 🏛 Lieu de création
            g.DrawString(lieu ?? "", font, brush, new PointF(100, 225));

            // 📆 Date de création
            g.DrawString(datePlice ?? "", font, brush, new PointF(200, 230));

            // 📅 Échéance en bas
            g.DrawString(dateEcheance ?? "", font, brush, new PointF(295, 230));

            // 🔢 RIB décomposé
            g.DrawString(codeEtab, font, brush, new PointF(83, 269)); // Code étab.
            g.DrawString(codeAgence, font, brush, new PointF(111, 269)); // Code agence
            g.DrawString(numCompte, font, brush, new PointF(160, 269)); // Num compte
            g.DrawString(cle, font, brush, new PointF(330, 271)); // Clé

            // 🧾 Nom du client tiré (à droite)
            g.DrawString(nomClient ?? "", font, brush, new PointF(400, 300));

            // 📌 Domiciliation (par exemple nom de l'agence)
            g.DrawString(nomBanque ?? "", font, brush, new PointF(550, 290));
        }

        private string ConvertirMontantEnLettres(decimal montant)
        {
            // On récupère uniquement la partie entière pour simplifier
            long partieEntiere = (long)Math.Floor(montant);
            int partieDecimale = (int)((montant - partieEntiere) * 100);

            string lettres = partieEntiere.ToWords(new CultureInfo("fr-FR"));

            if (partieDecimale > 0)
            {
                lettres += " dinars et " + partieDecimale.ToString("00") + " millimes";
            }
            else
            {
                lettres += " dinars";
            }

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(lettres);
        }

        private (string codeEtab, string codeAgence, string numCompte, string cle) DecomposerRIB(string rib)
        {
            string cleanRib = rib.Replace(" ", "").Trim();

            if (cleanRib.Length != 20)
                throw new Exception("Le RIB doit contenir exactement 20 chiffres.");

            string codeEtab = cleanRib.Substring(0, 2);
            string codeAgence = cleanRib.Substring(2, 3);
            string numCompte = cleanRib.Substring(5, 13);
            string cle = cleanRib.Substring(18, 2);

            return (codeEtab, codeAgence, numCompte, cle);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            ImprimerEcheance imp = new ImprimerEcheance();
            imp.ShowDialog(this);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            ListeEcheanceNonPayee ll = new ListeEcheanceNonPayee();
            ll.ShowDialog(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string searchTerm = txtRech.Text.Trim().ToLower();

            // Si le champ de recherche est vide, recharger toutes les données
            if (string.IsNullOrEmpty(searchTerm))
            {
                loadListePoliceNonPayee();
                return;
            }

            bool found = false;

            // Parcourir toutes les lignes du DataGridView
            foreach (DataGridViewRow row in dgvClient.Rows)
            {
                // Vérifier si la ligne n'est pas une ligne vide (peut arriver selon la configuration)
                if (!row.IsNewRow)
                {
                    // Vérifier chaque colonne pertinente
                    bool match =
                        (row.Cells["cdcos"].Value?.ToString().ToLower().Contains(searchTerm) ?? false) || // CIN
                        (row.Cells["NomPren"].Value?.ToString().ToLower().Contains(searchTerm) ?? false); // NomPren

                    // Afficher ou masquer la ligne selon si elle correspond
                    row.Visible = match;

                    if (match)
                    {
                        found = true;
                        // Optionnel: Sélectionner la première ligne trouvée
                        // dgvClient.CurrentCell = row.Cells[0];
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("Aucun client trouvé.");
                // Réafficher toutes les lignes si rien n'est trouvé
                foreach (DataGridViewRow row in dgvClient.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        row.Visible = true;
                    }
                }
            }
        }
    }
}