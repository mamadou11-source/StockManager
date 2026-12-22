namespace StockManager.Models;

public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public string Categorie { get; set; } = string.Empty;

    /// <summary>Prix avec taxes (TPS + TVQ). Calculé, non stocké en base.</summary>
    public decimal PrixTTC { get; set; }
}
