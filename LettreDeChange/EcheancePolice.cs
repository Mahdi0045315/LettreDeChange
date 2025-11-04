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
using Models;
using Font = System.Drawing.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Font;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Geom;
using iText.IO.Font.Constants;
using iText.Layout.Properties;
using Microsoft.EntityFrameworkCore;

namespace LettreDeChange
{
    public partial class EcheancePolice : Form
    {
        private int idPolice;
        private decimal montantTot;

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

        public EcheancePolice(int idPolice, decimal montantTot)
        {
            InitializeComponent();
            this.idPolice = idPolice;
            this.montantTot = montantTot;
            printDoc.PrintPage += PrintDoc_PrintPage;
            FormEcheances_Load();
        }

        private void FormEcheances_Load()
        {
            dgvliste.ReadOnly = false;
            dgvliste.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvliste.AllowUserToAddRows = false;

            using (ApplicationDbContext dbContext = new ApplicationDbContext())
            {
                var echeances = dbContext.Echeances
                    .Where(ech => ech.PoliceId == idPolice)
                    .ToList();

                dgvliste.Rows.Clear();

                foreach (var ech in echeances)
                {
                    dgvliste.Rows.Add(
                        ech.IdEch,
                        ech.Montant,
                        ech.DateEch
                    );
                }
            }
        }

        private void selectAll_CheckedChanged(object sender, EventArgs e)
        {
            bool toutCocher = true;

            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                if (Convert.ToBoolean(row.Cells["check"].Value) == true)
                {
                    toutCocher = false;
                    break;
                }
            }

            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                row.Cells["check"].Value = toutCocher;
            }
        }

        private void dgvliste_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvliste.Columns.Count > e.ColumnIndex)
            {
                var columnName = dgvliste.Columns[e.ColumnIndex].Name;
                var cellValue = dgvliste.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                if (columnName == "montant")
                {
                    if (!decimal.TryParse(cellValue?.ToString(), out _))
                    {
                        dgvliste.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                    }
                }
                else if (columnName == "date")
                {
                    if (!DateTime.TryParse(cellValue?.ToString(), out _))
                    {
                        MessageBox.Show("Date invalide !");
                        dgvliste.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = DateTime.Now;
                    }
                }
            }
        }

        private void btnImp_Click(object sender, EventArgs e)
        {
            decimal montantT = 0;

            using (var db = new ApplicationDbContext())
            {
                foreach (DataGridViewRow row in dgvliste.Rows)
                {
                    if (!row.IsNewRow && row.Cells["montant"]?.Value != null && row.Cells["Numero"]?.Value != null)
                    {
                        if (decimal.TryParse(row.Cells["montant"].Value.ToString(), out decimal nouveauMontant) &&
                            int.TryParse(row.Cells["Numero"].Value.ToString(), out int idEcheance))
                        {
                            montantT += nouveauMontant;
                            var echeance = db.Echeances.FirstOrDefault(e => e.IdEch == idEcheance);
                            if (echeance != null)
                            {
                                echeance.Montant = nouveauMontant;
                                if (row.Cells["date"]?.Value != null &&
                                    DateTime.TryParse(row.Cells["date"].Value.ToString(), out DateTime nouvelleDate))
                                {
                                    echeance.DateEch = nouvelleDate;
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Valeur invalide dans les colonnes 'montant'.");
                            return;
                        }
                    }
                }
                db.SaveChanges();
            }

            if (montantT != montantTot)
            {
                MessageBox.Show("Vérifiez le montant total. Somme trouvée : " + montantT);
                return;
            }

            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                if (!row.IsNewRow && Convert.ToBoolean(row.Cells["check"].Value))
                {
                    int idEch = Convert.ToInt32(row.Cells["Numero"].Value);

                    using (var db = new ApplicationDbContext())
                    {
                        var echeance = db.Echeances
                            .Include(e => e.Police)
                            .ThenInclude(p => p.Client)
                            .FirstOrDefault(e => e.IdEch == idEch);

                        if (echeance == null || echeance.Police == null || echeance.Police.Client == null)
                        {
                            MessageBox.Show($"Échéance {idEch} introuvable ou données incomplètes.");
                            continue;
                        }

                        var police = echeance.Police;
                        var client = police.Client;

                        dateEcheance = echeance.DateEch.ToShortDateString();
                        datePlice = police.DateRes.ToShortDateString();
                        montantChiffre = echeance.Montant.ToString();
                        rib = client.NumRIP ?? "";
                        lieu = police.Lieu ?? "";
                        nomBanque = client.NomBanq ?? "";
                        nomClient = client.NomPren ?? "";
                        montantLettre = ConvertirMontantEnLettres(echeance.Montant);
                    }
                    //printDoc.PrinterSettings.PrinterName = "EPSON L3250 Series";

                    printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    printDoc.Print();
                }
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            using Font font = new Font("Arial", 10, FontStyle.Bold);
            Brush brush = Brushes.Black;

            var (codeEtab, codeAgence, numCompte, cle) = DecomposerRIB(rib);

            montantChiffre = "#" + montantChiffre + "#";

            g.DrawString(lieu, font, brush, new PointF(400, 39));
            g.DrawString(dateEcheance, font, brush, new PointF(280, 60));
            g.DrawString(datePlice, font, brush, new PointF(405, 60));

            g.DrawString(codeEtab, font, brush, new PointF(276, 95));
            g.DrawString(codeAgence, font, brush, new PointF(310, 95));
            g.DrawString(numCompte, font, brush, new PointF(360, 95));
            g.DrawString(cle, font, brush, new PointF(530, 95));

            g.DrawString(montantChiffre, font, brush, new PointF(625, 93));
            g.DrawString(montantChiffre, font, brush, new PointF(625, 153));
            g.DrawString(montantLettre, font, brush, new PointF(150, 185));
            g.DrawString(nomTireur, font, brush, new PointF(320, 163));

            g.DrawString(lieu, font, brush, new PointF(100, 225));
            g.DrawString(datePlice, font, brush, new PointF(200, 230));
            g.DrawString(dateEcheance, font, brush, new PointF(295, 230));

            g.DrawString(codeEtab, font, brush, new PointF(83, 269));
            g.DrawString(codeAgence, font, brush, new PointF(111, 269));
            g.DrawString(numCompte, font, brush, new PointF(160, 269));
            g.DrawString(cle, font, brush, new PointF(330, 271));

            g.DrawString(nomClient, font, brush, new PointF(400, 300));
            g.DrawString(nomBanque, font, brush, new PointF(550, 290));
        }

        private string ConvertirMontantEnLettres(decimal montant)
        {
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
            string cleanRib = (rib ?? "").Replace(" ", "").Trim();

            if (cleanRib.Length != 20)
                return ("", "", "", "");

            string codeEtab = cleanRib.Substring(0, 2);
            string codeAgence = cleanRib.Substring(2, 3);
            string numCompte = cleanRib.Substring(5, 13);
            string cle = cleanRib.Substring(18, 2);

            return (codeEtab, codeAgence, numCompte, cle);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvliste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
