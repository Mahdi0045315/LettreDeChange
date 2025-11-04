namespace Models;

public class Echeance
{
    public int IdEch { get; set; }
    public DateTime DateEch { get; set; }
    public decimal Montant { get; set; }
    
    public string Etat { get; set; }

    // Clé étrangère
    public int PoliceId { get; set; }
    public Police? Police { get; set; }
}
