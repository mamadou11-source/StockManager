using System.Data;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace StockManager.DAL;

public class InventaireDAL
{
    private readonly string _chaineConnexion;

    public InventaireDAL()
    {
        _chaineConnexion = ConfigurationManager
            .ConnectionStrings["StockDB"]!.ConnectionString;
    }
    public DataSet ChargerInventaire()
    {
        var ds = new DataSet();

        using var connexion = new SqlConnection(_chaineConnexion);

        connexion.Open();

        using var adapterProduits = new SqlDataAdapter(
            "SELECT * FROM dbo.Produits", connexion);

        using var adapterStocks = new SqlDataAdapter(
            "SELECT * FROM dbo.Stocks", connexion);

        adapterProduits.Fill(ds, "Produits");
        adapterStocks.Fill(ds, "Stocks");

        DataColumn parentColumn = ds.Tables["Produits"]!.Columns["Id"]!;
        DataColumn childColumn = ds.Tables["Stocks"]!.Columns["ProduitId"]!;

        ds.Relations.Add(
            "FK_Stocks_Produits",
            parentColumn,
            childColumn
        );

        return ds;
    }
}