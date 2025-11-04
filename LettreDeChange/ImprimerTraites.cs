using Microsoft.EntityFrameworkCore;
using Models;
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

namespace LettreDeChange
{
    public partial class ImprimerTraites : Form
    {
        private DateTime dateEcheance;
        private string datePolice;
        private string rib;
        private string lieu;
        private string nomBanque;
        private string nomClient;
        private decimal nbTraite;
        private decimal montantTotale;
        private string nomTireur = "Borcheni Hana";

        private string montantChiffre = "";
        private string montantLettre = "";
        private string dateEchCourante = "";

        PrintDocument printDoc = new PrintDocument();

        public ImprimerTraites(string nomClient, string nomBanque, string rib, string lieu, string datePolice,
            DateTime dateEcheance, decimal montantTotale, decimal nbTraite)
        {
            InitializeComponent();
            this.nomBanque = nomBanque;
            this.nomClient = nomClient;
            this.rib = rib;
            this.lieu = lieu;
            this.nbTraite = nbTraite;
            this.montantTotale = montantTotale;
            this.dateEcheance = dateEcheance;
            this.datePolice = datePolice;
            loadListeTraites();
            printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void loadListeTraites()
        {
            dgvliste.ReadOnly = false;
            dgvliste.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvliste.AllowUserToAddRows = false;
            dgvliste.Rows.Clear();

            for (int i = 1; i <= nbTraite; i++)
            {
                dgvliste.Rows.Add(
                    i,
                    montantTotale / nbTraite,
                    dateEcheance.AddMonths(i - 1)
                );
            }
        }

        private void dgvliste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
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

            // Étape 1 : Calcul du montant total
            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                if (!row.IsNewRow)
                {
                    object montantCell = row.Cells["montant"]?.Value;

                    if (montantCell != null && decimal.TryParse(montantCell.ToString(), out decimal montant))
                    {
                        montantT += montant;
                    }
                    else
                    {
                        MessageBox.Show("Valeur invalide ou vide dans la colonne 'montant'.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }

            // Étape 2 : Vérification du total
            if (montantT != montantTotale)
            {
                MessageBox.Show($"Montant total incorrect.\nAttendu : {montantTotale:N3}\nTrouvé : {montantT:N3}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Étape 3 : Impression des lignes cochées
            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                if (!row.IsNewRow)
                {
                    object checkCell = row.Cells["check"]?.Value;

                    bool estCoche = false;
                    if (checkCell != null && bool.TryParse(checkCell.ToString(), out bool val))
                        estCoche = val;

                    if (estCoche)
                    {
                        string montantStr = row.Cells["montant"]?.Value?.ToString();
                        string dateStr = row.Cells["date"]?.Value?.ToString();

                        if (decimal.TryParse(montantStr, out decimal montant) &&
                            DateTime.TryParse(dateStr, out DateTime dateEch))
                        {
                            montantChiffre = montant.ToString("N3");
                            montantLettre = ConvertirMontantEnLettres(montant); // ta méthode pour convertir en lettres
                            dateEchCourante = dateEch.ToString("dd/MM/yyyy");

                            try
                            {
                                // Configuration de l'imprimante
                                printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                                // printDoc.PrinterSettings.PrinterName = "EPSON L3250 Series"; // si tu veux utiliser une imprimante physique

                                printDoc.Print();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Erreur lors de l'impression : " + ex.Message, "Erreur",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Montant ou date invalide pour une des lignes cochées.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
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
            g.DrawString(dateEchCourante, font, brush, new PointF(280, 60));
            g.DrawString(datePolice, font, brush, new PointF(405, 60));

            g.DrawString(codeEtab, font, brush, new PointF(276, 95));
            g.DrawString(codeAgence, font, brush, new PointF(310, 95));
            g.DrawString(numCompte, font, brush, new PointF(360, 95));
            g.DrawString(cle, font, brush, new PointF(530, 95));

            g.DrawString(montantChiffre, font, brush, new PointF(625, 93));
            g.DrawString(montantChiffre, font, brush, new PointF(625, 153));
            g.DrawString(montantLettre, font, brush, new PointF(150, 185));
            g.DrawString(nomTireur, font, brush, new PointF(320, 163));

            g.DrawString(lieu, font, brush, new PointF(100, 225));
            g.DrawString(datePolice, font, brush, new PointF(200, 230));
            g.DrawString(dateEchCourante, font, brush, new PointF(295, 230));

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
                lettres += " dinars et " + partieDecimale.ToString("00") + " millimes";
            else
                lettres += " dinars";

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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool toutCocher = true;

            // Si au moins une ligne est déjà cochée, on va décocher tout
            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                if (Convert.ToBoolean(row.Cells["check"].Value) == true)
                {
                    toutCocher = false;
                    break;
                }
            }

            // Cocher ou décocher toutes les lignes
            foreach (DataGridViewRow row in dgvliste.Rows)
            {
                row.Cells["check"].Value = toutCocher;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}