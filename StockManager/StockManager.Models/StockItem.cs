namespace StockManager.Models;

/// <summary>Une ligne de stock : quantité d'un produit et seuil d'alerte.</summary>
public class StockItem
{
    public int Id { get; set; }
    public int ProduitId { get; set; }
    public int Quantite { get; set; }
    public int Seuil { get; set; }
}
