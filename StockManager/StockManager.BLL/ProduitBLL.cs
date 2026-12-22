using StockManager.DAL;
using StockManager.Models;

namespace StockManager.BLL;

public class ProduitBLL
{
    private readonly ProduitDAL _dal = new();

    private const decimal TAUX_TAXES = 0.14975m;

    public List<Produit> GetAll()
    {
        var produits = _dal.GetAll();

        foreach (var p in produits)
        {
            p.PrixTTC = Math.Round(p.Prix * (1 + TAUX_TAXES), 2);
        }

        return produits;
    }

    public void Ajouter(Produit p) => _dal.Ajouter(p);
}