using Microsoft.EntityFrameworkCore;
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

namespace LettreDeChange
{
    public partial class ListeEcheanceNonPayee : Form
    {
        public ListeEcheanceNonPayee()
        {
            InitializeComponent();
            loadListeEcheanceNonPayee();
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
                                loadListeEcheanceNonPayee(); // Recharge la liste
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
        public void loadListeEcheanceNonPayee()
        {
            dgvliste.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvliste.AllowUserToAddRows = false;

            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                DateTime today = DateTime.Today;

                var echeances = dbContext.Echeances
                    .Include(e => e.Police)
                    .ThenInclude(p => p.Client)
                    .Where(e => e.Etat == "Non Payée"
                                && e.DateEch < today)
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

        private void label10_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.ShowDialog(this);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Client c=new Client();
            c.ShowDialog(this);
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AddPolice a = new AddPolice();
            a.ShowDialog(this);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            ListePoliceNonPayee lp = new ListePoliceNonPayee();
            lp.ShowDialog(this);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            ImprimerEcheance a = new ImprimerEcheance();
            a.ShowDialog(this);
        }
    }

}
