using StockManager.DAL;
using StockManager.Models;

namespace StockManager.BLL;

public class StockBLL
{
    private readonly StockDAL _dal = new();
    private readonly ProduitBLL _produitBll = new();

    public List<StockItem> GetAll() => _dal.GetAll();

    public void Ajouter(StockItem item) => _dal.Ajouter(item);

    public void Supprimer(int id) => _dal.Supprimer(id);

    /// <summary>Lignes de stock enrichies du nom du produit, pour l'affichage.</summary>
    public List<StockLigne> GetLignes()
    {
        var produits = _produitBll.GetAll().ToDictionary(p => p.Id);

        return _dal.GetAll()
            .Select(s => new StockLigne
            {
                Id = s.Id,
                ProduitId = s.ProduitId,
                NomProduit = produits.TryGetValue(s.ProduitId, out var p) ? p.Nom : "(produit inconnu)",
                Quantite = s.Quantite,
                Seuil = s.Seuil,
                EnAlerte = s.Quantite <= s.Seuil
            })
            .ToList();
    }
    public List<StockLigne> GetAlertes() => _dal.GetAlertes();
    public List<StatCategorie> StatistiquesParCategorie()
    {
        var produits = _produitBll.GetAll().ToList();
        var stocks = _dal.GetAll().ToList();

        return stocks
            .Join(
                produits,
                s => s.ProduitId,
                p => p.Id,
                (s, p) => new
                {
                    p.Categorie,
                    s.Quantite
                })
            .GroupBy(x => x.Categorie)
            .Select(g => new StatCategorie
            {
                Categorie = g.Key,
                NombreProduits = g.Count(),
                QuantiteTotale = g.Sum(x => x.Quantite)
            })
            .OrderByDescending(x => x.QuantiteTotale)
            .ToList();
    }
}
