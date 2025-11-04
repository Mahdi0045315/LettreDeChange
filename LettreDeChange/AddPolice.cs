using System.Runtime.InteropServices.JavaScript;
using Microsoft.EntityFrameworkCore;
using Models;

namespace LettreDeChange;

public partial class AddPolice : Form
{
    public AddPolice()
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
            string lieu = txtLieu.Text.Trim();
            decimal montant = montTot.Value;
            int nbMois = (int)this.nbMois.Value;
            DateTime date = dateAct.Value;
            DateTime paymentDate = this.paymentDate.Value;
            int client = (int)cbClient.SelectedValue;

            if (!string.IsNullOrWhiteSpace(lieu) && montant > 0)
            {
                Models.Police p = new Models.Police()
                {
                    Lieu = lieu,
                    MontTot = montant,
                    NbMois = nbMois,
                    DateRes = date,
                    Etat = "Non Payée",
                    ClientId = client,
                };
                dbContext.Polices.Add(p);
                dbContext.SaveChanges();
                for (int i = 0; i < nbMois; i++)
                {
                    Models.Echeance ech = new Models.Echeance()
                    {
                        DateEch = paymentDate.AddMonths(i),
                        Montant = montant / nbMois,
                        Etat = "Non Payée",
                        PoliceId = p.IdPol,

                    };
                    dbContext.Echeances.Add(ech);
                }
                dbContext.SaveChanges();
                EcheancePolice listeech = new EcheancePolice(p.IdPol, p.MontTot);
                listeech.ShowDialog(this);
                clear();

            }

            else
            {
                MessageBox.Show("Veuillez remplir tous les champs correctement");
            }
        }
        catch (FormatException)
        {
            MessageBox.Show(
                "Format de données invalide. Vérifiez que les champs numériques ne contiennent que des chiffres.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erreur lors de l'ajout du Police : " + ex.Message);
        }


        loadClient();
    }

    private void clear()
    {
        montTot.Value = 0;
        nbMois.Value = 0;
        txtLieu.Clear();


    }

    private void loadClient()
    {
        ApplicationDbContext dbContext = new ApplicationDbContext();
        var clients = dbContext.Clients.Select(c => new
        {
            Id = c.IdClient, // ou c.ClientId selon ta classe
            CIN = c.NomPren + "    " + c.CodeSocitaire
        })
            .ToList();

        cbClient.DataSource = clients;
        cbClient.DisplayMember = "CIN"; // Ce qui sera affiché dans la liste
        cbClient.ValueMember = "Id";
        cbClient.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        cbClient.AutoCompleteSource = AutoCompleteSource.ListItems;
        cbClient.DropDownStyle = ComboBoxStyle.DropDown;
    }

    private void accueil_Click(object sender, EventArgs e)
    {
        Dashboard d = new Dashboard();
        d.ShowDialog(this);
    }


    private void liste_click(object sender, EventArgs e)
    {
        ListePoliceNonPayee police = new ListePoliceNonPayee();
        police.ShowDialog(this);
    }



    private void client_click(object sender, EventArgs e)
    {
        Client client = new Client();
        client.ShowDialog(this);
    }

    private void label13_Click(object sender, EventArgs e)
    {
        ImprimerEcheance imp = new ImprimerEcheance();
        imp.ShowDialog(this);
    }

    private void label11_Click(object sender, EventArgs e)
    {
        ListeEcheanceNonPayee echh = new ListeEcheanceNonPayee();
        echh.ShowDialog(this);
    }
}