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

namespace LettreDeChange
{
    public partial class ImprimerEcheance : Form
    {
        private DateTime dateEcheance;
        private string datePlice = "";
        private string rib = "";
        private string lieu = "";
        private string nomBanque = "";
        private string nomClient = "";
        private decimal nbTraite = 0;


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

        public ImprimerEcheance()
        {
            InitializeComponent();
        }

        private void txtRip_TextChanged(object sender, EventArgs e)
        {
            string rip = txtRip.Text.Trim();
            if (rip.Length >= 2 && codeBanques.TryGetValue(rip.Substring(0, 2), out string abrev))
            {
                txtNomBan.Text = abrev;
            }
            else
            {
                txtNomBan.Text = "";
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.ShowDialog(this);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            ListePoliceNonPayee l = new ListePoliceNonPayee();
            l.ShowDialog(this);

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Client c = new Client();
            c.ShowDialog(this);
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AddPolice addPolice = new AddPolice();
            addPolice.ShowDialog(this);
        }

        private void btnEnrg_Click(object sender, EventArgs e)
        {
            nomClient = txtNom.Text.Trim();
            nomBanque = txtNomBan.Text.Trim();
            rib = txtRip.Text.Trim();
            lieu = txtLieu.Text.Trim();
            datePlice = dateCreation.Value.ToString("dd/MM/yyyy");
            dateEcheance = dateEch.Value;
            decimal montantTotale = montTot.Value;
            nbTraite = nbTraites.Value;
            ImprimerTraites imptre = new ImprimerTraites(nomClient, nomBanque, rib, lieu, datePlice, dateEcheance, montantTotale, nbTraite);
            imptre.ShowDialog(this);


        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtNom.Clear();
            txtNomBan.Clear();
            txtRip.Clear();
            nbTraites.Value = 0;
            txtLieu.Clear();
            montTot.Value = 0;

        }

        private void label14_Click(object sender, EventArgs e)
        {
            ListeEcheanceNonPayee echh = new ListeEcheanceNonPayee();
            echh.ShowDialog(this);
        }
    }
}