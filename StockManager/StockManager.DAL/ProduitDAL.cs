using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using StockManager.Models;

namespace StockManager.DAL;

public class ProduitDAL
{
    private readonly string _chaineConnexion;

    public ProduitDAL()
    {
        _chaineConnexion = ConfigurationManager
            .ConnectionStrings["StockDB"]!.ConnectionString;
    }

    // Récupération avec Entity Framework Core
    public List<Produit> GetAll()
    {
        using var context = new StockContext();

        return context.Produits
            .AsNoTracking()
            .OrderBy(p => p.Nom)
            .ToList();
    }

    // Ajout avec ADO.NET
    public void Ajouter(Produit p)
    {
        if (string.IsNullOrWhiteSpace(p.Nom))
            throw new ArgumentException("Le nom du produit est obligatoire.");

        if (p.Prix <= 0)
            throw new ArgumentException("Le prix doit être supérieur à 0.");

        using var cn = new SqlConnection(_chaineConnexion);
        cn.Open();

        using var cmd = new SqlCommand(
            "INSERT INTO Produits (Nom, Prix, Categorie) VALUES (@nom, @prix, @cat)", cn);

        cmd.Parameters.AddWithValue("@nom", p.Nom);
        cmd.Parameters.AddWithValue("@prix", p.Prix);
        cmd.Parameters.AddWithValue("@cat", p.Categorie ?? string.Empty);

        cmd.ExecuteNonQuery();
    }
}