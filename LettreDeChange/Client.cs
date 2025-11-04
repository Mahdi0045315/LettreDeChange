using Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LettreDeChange
{
    public partial class Client : Form
    {
        private readonly Dictionary<string, string> codeBanques = new Dictionary<string, string>
        {
            { "00", "BCT" }, { "01", "ATB" }, { "02", "BFT" }, { "03", "BNA" }, { "04", "BS" },
            { "05", "BT" }, { "07", "AB" }, { "08", "BIAT" }, { "09", "BDET" }, { "10", "STB" },
            { "11", "UBCI" }, { "12", "UIB" }, { "14", "BH" }, { "16", "CITIBANK" }, { "17", "CCP" },
            { "18", "BNDT" }, { "20", "BTK" }, { "21", "STUSID" }, { "23", "QNB" }, { "24", "BTE" },
            { "25", "BZ" }, { "26", "BTL" }, { "27", "BTS" }, { "28", "ABC" }, { "31", "BCMA" },
            { "32", "BEST" }, { "33", "NAIB" }, { "35", "ALUBAF" }, { "47", "WIB" }, { "66", "CMCAT" },
            { "72", "UTB" }, { "73", "TIB" }, { "74", "LINC" }, { "75", "CITIBANK (ancien)" }
        };

        public Client()
        {
            InitializeComponent();
            loadClient();
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ApplicationDbContext dbContext = new ApplicationDbContext();

                // Récupération et nettoyage des champs
                string nomPren = txtNomPren.Text.Trim();
                int numTel = (int)txtNumTel.Value;
                string nomBanque = txtNomBanque.Text.Trim();
                string adresse = txtAdr.Text.Trim();
                string codeSoc = txtCdSoc.Text.Trim(); // ← code societaire ici
                string rip = txtRib.Text.Trim();
                string cin = numCin.Text.Trim();
                int id = (int)this.id.Value;

                // ✅ Validation des champs obligatoires
                if (string.IsNullOrWhiteSpace(nomPren))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.");
                    return;
                }

                // ✅ Vérification du format CIN (8 chiffres)
                /*if (cin.Length != 8 || !cin.All(char.IsDigit))
                {
                    MessageBox.Show("Le CIN doit contenir exactement 8 chiffres.");
                    return;
                }

                // ✅ Vérification du format RIP (20 chiffres)
                if (rip.Length != 20 || !rip.All(char.IsDigit))
                {
                    MessageBox.Show("Le RIB doit contenir exactement 20 chiffres.");
                    return;
                }*/

                // Création de l’objet client
                var c = new Models.Client
                {
                    NomPren = nomPren,
                    NumRIP = rip,
                    NumTel = numTel,
                    CIN = cin,
                    NomBanq = nomBanque,
                    Adress = adresse,
                    CodeSocitaire = codeSoc,
                    IdClient = id
                };

                if (c.IdClient == 0)
                {
                    // ⚠️ Vérifier unicité du CIN
                    bool cinExiste = dbContext.Clients.Any(cl => cl.CIN == c.CIN);
                    if (cinExiste)
                    {
                        MessageBox.Show("Un client avec ce CIN existe déjà.");
                        clear();
                        return;
                    }

                    // ⚠️ Vérifier unicité du Code Societaire
                    bool codeSocExiste = dbContext.Clients.Any(cl => cl.CodeSocitaire == c.CodeSocitaire);
                    if (codeSocExiste)
                    {
                        MessageBox.Show("Un client avec ce code sociétaire existe déjà.");
                        clear();
                        return;
                    }

                    dbContext.Clients.Add(c);
                    dbContext.SaveChanges();
                    MessageBox.Show("Le client a été ajouté avec succès !");
                }
                else
                {
                    dbContext.Entry(c).State = EntityState.Modified;
                    dbContext.SaveChanges();
                    btnSave.Text = "Enregistrer";
                    MessageBox.Show("Le client a été modifié avec succès !");
                }

                clear();
                loadClient();
            }
            catch (OverflowException)
            {
                MessageBox.Show(
                    "Une des valeurs numériques est trop grande. Vérifiez le numéro de téléphone, le RIB ou le CIN.");
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Format de données invalide. Vérifiez que les champs numériques ne contiennent que des chiffres.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout du client : " + ex.Message);
            }
        }

        private void loadClient()
        {
            dgvClient.ReadOnly = false; // Important
            dgvClient.EditMode = DataGridViewEditMode.EditOnEnter; // Ou EditOnKeystroke
            dgvClient.AllowUserToAddRows = false;
            ApplicationDbContext dbContext = new ApplicationDbContext();
            var clients = dbContext.Clients.ToList();

            dgvClient.Rows.Clear(); // Nettoyer si déjà des données

            foreach (var client in clients)
            {
                dgvClient.Rows.Add(
                    client.IdClient,
                    client.NomPren,
                    client.CodeSocitaire,
                    client.NumTel
                );
            }
        }

        private void dgvClient_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSave.Text = "Modifier";
            if (e.RowIndex >= 0) // Pour éviter les en-têtes
            {
                // 1. Récupérer la ligne cliquée
                DataGridViewRow row = dgvClient.Rows[e.RowIndex];

                // 2. Récupérer l'ID du client (colonne 0)
                int idClient = Convert.ToInt32(row.Cells[0].Value);

                // 3. Récupérer le client depuis la base de données avec EF
                ApplicationDbContext dbContext = new ApplicationDbContext();

                Models.Client client = dbContext.Clients.FirstOrDefault(c => c.IdClient == idClient);

                if (client != null)
                {
                    // Exemple : afficher dans des TextBox
                    txtNomPren.Text = client.NomPren;
                    numCin.Text = client.CIN;
                    txtNumTel.Value = client.NumTel;
                    txtAdr.Text = client.Adress;
                    txtNomBanque.Text = client.NomBanq;
                    txtCdSoc.Text = client.CodeSocitaire;
                    txtRib.Text = client.NumRIP;
                    id.Value = client.IdClient;
                }
                else
                {
                    MessageBox.Show("Client introuvable dans la base.");
                }
            }
        }

        private void btnSupprim_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirmer ?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                DialogResult.Yes)
            {
                ApplicationDbContext dbContext = new ApplicationDbContext();
                string nomPren = txtNomPren.Text.Trim();
                int numTel = (int)txtNumTel.Value;
                string nomBanque = txtNomBanque.Text.Trim();
                string adresse = txtAdr.Text.Trim();
                string email = txtCdSoc.Text.Trim();
                string rip = txtRib.Text.Trim();
                string cin = numCin.Text.Trim();
                int id = (int)this.id.Value;
                Models.Client c = new Models.Client();
                c.NomPren = nomPren;
                c.NumRIP = rip;
                c.NumTel = numTel; // Long car peut dépasser int
                c.CIN = cin;
                c.NomBanq = nomBanque;
                c.Adress = adresse;
                c.CodeSocitaire = email;
                c.IdClient = id;
                var entry = dbContext.Entry(c);
                if (entry.State == EntityState.Detached)
                {
                    dbContext.Clients.Attach(c);
                    dbContext.Clients.Remove(c);
                    dbContext.SaveChanges();
                    loadClient();
                    clear();
                    MessageBox.Show("Client a éte supprimeé");
                }
            }
        }

        private void clear()
        {
            txtNomPren.Clear();
            txtNumTel.Value = 0;
            txtRib.Clear();
            numCin.Clear();
            txtAdr.Clear();
            txtNomBanque.Clear();
            txtCdSoc.Clear();
            id.Value = 0;
            btnSave.Text = "Enregistrer";
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void accueil_click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.ShowDialog(this);
        }


        private void liste_click(object sender, EventArgs e)
        {
            ListePoliceNonPayee police = new ListePoliceNonPayee();
            police.ShowDialog(this);
        }


        private void police_click(object sender, EventArgs e)
        {
            AddPolice police = new AddPolice();
            police.ShowDialog(this);
        }

        private void txtRib_TextChanged(object sender, EventArgs e)
        {
            string rip = txtRib.Text.Trim();
            if (rip.Length >= 2 && codeBanques.TryGetValue(rip.Substring(0, 2), out string abrev))
            {
                txtNomBanque.Text = abrev;
            }
            else
            {
                txtNomBanque.Text = "";
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {
            ImprimerEcheance imp = new ImprimerEcheance();
            imp.ShowDialog(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string searchTerm = txtRech.Text.Trim().ToLower();
           

            using (var dbContext = new ApplicationDbContext())
            {
                var results = dbContext.Clients
                    .Where(c =>
                        c.CIN.Contains(searchTerm) ||
                        c.NomPren.ToLower().Contains(searchTerm) ||
                        c.CodeSocitaire.Contains(searchTerm)
                    )
                    .ToList();

                dgvClient.Rows.Clear(); // or bind to DataSource

                foreach (var client in results)
                {
                    dgvClient.Rows.Add(
                        client.IdClient,
                        client.NomPren,
                        client.CIN,
                        //client.CodeSocitaire,
                        client.NumTel
                    );
                }

                if (results.Count == 0)
                {
                    MessageBox.Show("Aucun client trouvé.");
                    txtRech.Clear();
                    loadClient();

                }
            }
        }

        private void label14_Click(object sender, EventArgs e)
        {
            ListeEcheanceNonPayee echh = new ListeEcheanceNonPayee();
            echh.ShowDialog(this);
        }
    }
}