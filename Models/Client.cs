
namespace Models;

public class Client
{
    public int IdClient { get; set; }
    public string NomPren { get; set; } = string.Empty;
    public string? NumRIP { get; set; }
    public int NumTel { get; set; }
    public string? CIN { get; set; }
    public string? NomBanq { get; set; }
    public string? Adress { get; set; }
    public string? CodeSocitaire { get; set; }


    // Navigation property
    public ICollection<Police>? Polices { get; set; }
}