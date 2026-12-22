using System.Configuration;
using Microsoft.Data.SqlClient;
using StockManager.Models;

namespace StockManager.DAL;

public class StockDAL
{
    private readonly string _chaineConnexion;

    public StockDAL()
    {
        _chaineConnexion = ConfigurationManager
            .ConnectionStrings["StockDB"]!.ConnectionString;
    }

    // Récupérer tous les stocks depuis SQL Server
    public List<StockItem> GetAll()
    {
        var liste = new List<StockItem>();

        using var connexion = new SqlConnection(_chaineConnexion);

        string sql = @"SELECT Id, ProduitId, Quantite, Seuil
                       FROM dbo.Stocks";

        using var commande = new SqlCommand(sql, connexion);

        connexion.Open();

        using var lecteur = commande.ExecuteReader();

        while (lecteur.Read())
        {
            liste.Add(new StockItem
            {
                Id = lecteur.GetInt32(0),
                ProduitId = lecteur.GetInt32(1),
                Quantite = lecteur.GetInt32(2),
                Seuil = lecteur.GetInt32(3)
            });
        }

        return liste;
    }

    // Ajouter un stock dans SQL Server
    public void Ajouter(StockItem item)
    {
        // Validations métier (déplacées vers la BLL dans la Mission 2)
        if (item.ProduitId <= 0)
            throw new ArgumentException("Le produit est obligatoire.");

        if (item.Quantite < 0)
            throw new ArgumentException("La quantité ne peut pas être négative.");

        if (item.Seuil < 0)
            throw new ArgumentException("Le seuil ne peut pas être négatif.");

        using var connexion = new SqlConnection(_chaineConnexion);

        string sql = @"INSERT INTO dbo.Stocks
                       (ProduitId, Quantite, Seuil)
                       OUTPUT INSERTED.Id
                       VALUES (@ProduitId, @Quantite, @Seuil)";

        using var commande = new SqlCommand(sql, connexion);

        commande.Parameters.AddWithValue("@ProduitId", item.ProduitId);
        commande.Parameters.AddWithValue("@Quantite", item.Quantite);
        commande.Parameters.AddWithValue("@Seuil", item.Seuil);

        connexion.Open();

        item.Id = (int)commande.ExecuteScalar()!;
    }

    // Supprimer un stock depuis SQL Server
    public void Supprimer(int id)
    {
        using var connexion = new SqlConnection(_chaineConnexion);

        string sql = "DELETE FROM dbo.Stocks WHERE Id = @Id";

        using var commande = new SqlCommand(sql, connexion);

        commande.Parameters.AddWithValue("@Id", id);

        connexion.Open();

        commande.ExecuteNonQuery();
    }
    public List<StockLigne> GetAlertes()
    {
        var liste = new List<StockLigne>();

        using var connexion = new SqlConnection(_chaineConnexion);

        string sql = @"SELECT s.Id, s.ProduitId, p.Nom,
                          s.Quantite, s.Seuil
                   FROM Stocks s
                   INNER JOIN Produits p
                       ON p.Id = s.ProduitId
                   WHERE s.Quantite <= s.Seuil
                   ORDER BY p.Nom";

        using var commande = new SqlCommand(sql, connexion);

        connexion.Open();

        using var lecteur = commande.ExecuteReader();

        while (lecteur.Read())
        {
            liste.Add(new StockLigne
            {
                Id = lecteur.GetInt32(0),
                ProduitId = lecteur.GetInt32(1),
                NomProduit = lecteur.GetString(2),
                Quantite = lecteur.GetInt32(3),
                Seuil = lecteur.GetInt32(4),
                EnAlerte = true
            });
        }

        return liste;
    }
}