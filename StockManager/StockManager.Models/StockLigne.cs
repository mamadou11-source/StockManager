namespace StockManager.Models;

/// <summary>Objet d'affichage : une ligne de stock enrichie du nom du produit.</summary>
public class StockLigne
{
    public int Id { get; set; }
    public int ProduitId { get; set; }
    public string NomProduit { get; set; } = string.Empty;
    public int Quantite { get; set; }
    public int Seuil { get; set; }
    public bool EnAlerte { get; set; }
}
