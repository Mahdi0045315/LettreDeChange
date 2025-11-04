namespace Models;

public class Police
{
    public int IdPol { get; set; }
    public decimal MontTot { get; set; }
    public int NbMois { get; set; }
    public DateTime DateRes { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public string Etat { get; set; } = string.Empty;

    // Clé étrangère
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    // Navigation vers échéances
    public ICollection<Echeance>? Echeances { get; set; }
}
