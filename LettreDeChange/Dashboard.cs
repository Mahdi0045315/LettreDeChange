using Microsoft.EntityFrameworkCore;
using Models;
using OfficeOpenXml;
using System;
using System.IO;
using System.Windows.Forms;

namespace LettreDeChange
{
    public partial class Dashboard : Form
    {
        private int idEcheanceSelectionnee = -1;

        public Dashboard()
        {
            InitializeComponent();

            // Pour EPPlus 8.4.0, configurer la licence ainsi :
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            loadListePoliceNonPayee();
            dgvliste.CellContentClick += dgvliste_CellContentClick;
        }

        private void liste_Click(object sender, EventArgs e)
        {
            ListePoliceNonPayee police = new ListePoliceNonPayee();
            police.ShowDialog(this);
        }

        private void police_Click(object sender, EventArgs e)
        {
            AddPolice police = new AddPolice();
            police.ShowDialog(this);
        }

        private void client_Click(object sender, EventArgs e)
        {
            Client client = new Client();
            client.ShowDialog(this);
        }

        public void loadListePoliceNonPayee()
        {
            dgvliste.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvliste.AllowUserToAddRows = false;

            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                DateTime today = DateTime.Today;
                DateTime tomorrow = today.AddDays(1);

                var echeances = dbContext.Echeances
                    .Include(e => e.Police)
                    .ThenInclude(p => p.Client)
                    .Where(e => e.Etat == "Non Payée"
                                && e.DateEch >= today
                                && e.DateEch < tomorrow)
                    .ToList();

                dgvliste.Rows.Clear();

                foreach (var ech in echeances)
                {
                    dgvliste.Rows.Add(
                        ech.IdEch,
                        ech.Montant,
                        ech.Police.Client.NomPren,
                        ech.Police.Client.CodeSocitaire
                    );
                }
            }
        }


        private void label7_Click(object sender, EventArgs e)
        {
            ImprimerEcheance imp = new ImprimerEcheance();
            imp.ShowDialog(this);
        }

        private void btnExcel_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers Excel (*.xlsx)|*.xlsx";
            openFileDialog.Title = "Choisir un fichier Excel";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var fileInfo = new FileInfo(openFileDialog.FileName);

                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    using (var package = new ExcelPackage(fileInfo))
                    using (var dbContext = new ApplicationDbContext())
                    {
                        var worksheet = package.Workbook.Worksheets[0]; // 1ère feuille
                        int rowCount = worksheet.Dimension.Rows;

                        int ajoutés = 0;
                        int ignorés = 0;

                        for (int row = 2; row <= rowCount; row++) // on saute la première ligne (en-têtes)
                        {
                            string codeSoc = worksheet.Cells[row, 3].Text.Trim(); // Colonne C = 3
                            string nomPren = worksheet.Cells[row, 4].Text.Trim(); // Colonne D = 4

                            if (!string.IsNullOrWhiteSpace(codeSoc) && !string.IsNullOrWhiteSpace(nomPren))
                            {
                                bool exists = dbContext.Clients.Any(cl => cl.CodeSocitaire == codeSoc);

                                if (!exists)
                                {
                                    var client = new Models.Client
                                    {
                                        CodeSocitaire = codeSoc,
                                        NomPren = nomPren
                                    };

                                    dbContext.Clients.Add(client);
                                    ajoutés++;
                                }
                                else
                                {
                                    ignorés++;
                                }
                            }
                        }

                        dbContext.SaveChanges();
                        MessageBox.Show(
                            $"Importation réussie !\nClients ajoutés : {ajoutés}\nClients ignorés (déjà existants) : {ignorés}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void dgvliste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvliste.Rows.Count)
                return;

            if (dgvliste.Columns[e.ColumnIndex].Name == "Payer")
            {
                // Récupère l'ID de l'échéance depuis la colonne 0 (modifie si ta structure diffère)
                int idEcheance = Convert.ToInt32(dgvliste.Rows[e.RowIndex].Cells[0].Value);

                bool isChecked = (bool)(dgvliste.Rows[e.RowIndex].Cells["Payer"].EditedFormattedValue ?? false);

                if (isChecked)
                {
                    DialogResult confirm = MessageBox.Show("Confirmer le paiement ?", "Confirmation",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        using (ApplicationDbContext dbContext = new ApplicationDbContext())
                        {
                            var echeance = dbContext.Echeances
                                .Include(e => e.Police)
                                .FirstOrDefault(e => e.IdEch == idEcheance);

                            if (echeance != null && echeance.Etat == "Non Payée")
                            {
                                echeance.Etat = "Payée";
                                dbContext.SaveChanges();

                                // Vérifie s'il reste d'autres échéances impayées
                                var autresNonPayees = dbContext.Echeances
                                    .Where(e => e.PoliceId == echeance.PoliceId && e.Etat == "Non Payée")
                                    .ToList();

                                if (autresNonPayees.Count == 0)
                                {
                                    echeance.Police.Etat = "Payée";
                                    dbContext.SaveChanges();
                                }

                                MessageBox.Show("Échéance marquée comme payée.");
                                loadListePoliceNonPayee(); // Recharge la liste
                            }
                            else
                            {
                                MessageBox.Show("Échéance déjà payée ou introuvable.");
                            }
                        }
                    }
                    else
                    {
                        // Si annulation, décocher la case
                        dgvliste.Rows[e.RowIndex].Cells["Payer"].Value = false;
                    }
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            ListeEcheanceNonPayee lis = new ListeEcheanceNonPayee();
            lis.ShowDialog(this);
        }
    }
}