using StockManager.BLL;
using StockManager.Models;
using System.Data;

namespace StockManager.UI;

internal static class Program
{
    private static readonly StockBLL StockBll = new();
    private static readonly ProduitBLL ProduitBll = new();

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool continuer = true;

        while (continuer)
        {
            AfficherMenu();
            string choix = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            try
            {
                switch (choix)
                {
                    case "1": AfficherStock(); break;
                    case "2": AfficherProduits(); break;
                    case "3": AjouterStock(); break;
                    case "4": SupprimerStock(); break;
                    case "5": AjouterProduit(); break;
                    case "6": AfficherAlertes(); break;
                    case "7": AfficherInventaire(); break;
                    case "8": AfficherStatistiques(); break;
                    case "0": continuer = false; break;
                    default: Console.WriteLine("Choix invalide."); break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erreur : " + ex.Message);
                Console.ResetColor();
            }

            if (continuer)
            {
                Console.WriteLine("\nAppuyez sur Entrée pour continuer...");
                Console.ReadLine();
            }
        }
    }

    private static void AfficherMenu()
    {
        Console.Clear();
        Console.WriteLine("=== StockManager ===");
        Console.WriteLine("1. Lister le stock");
        Console.WriteLine("2. Lister les produits");
        Console.WriteLine("3. Ajouter une ligne de stock");
        Console.WriteLine("4. Supprimer une ligne de stock");
        Console.WriteLine("5. Ajouter un produit");
        Console.WriteLine("6. Alertes de stock faible");
        Console.WriteLine("7. Inventaire par produit (mode déconnecté)");
        Console.WriteLine("8. Statistiques par catégorie");
        Console.WriteLine("0. Quitter");
        Console.Write("Votre choix : ");
    }

    private static void AfficherStock()
    {
        var lignes = StockBll.GetLignes();
        Console.WriteLine($"{"Id",-4}{"Produit",-28}{"Qté",6}{"Seuil",7}");
        foreach (var l in lignes)
            Console.WriteLine($"{l.Id,-4}{l.NomProduit,-28}{l.Quantite,6}{l.Seuil,7}{(l.EnAlerte ? "  (!)" : "")}");
        Console.WriteLine($"\n{lignes.Count} ligne(s).");
    }

    private static void AfficherProduits()
    {
        var produits = ProduitBll.GetAll();
        Console.WriteLine($"{"Id",-4}{"Nom",-28}{"Prix",10}{"Prix TTC",11}  Catégorie");
        foreach (var p in produits)
            Console.WriteLine($"{p.Id,-4}{p.Nom,-28}{p.Prix,10:F2}{p.PrixTTC,11:F2}  {p.Categorie}");
        Console.WriteLine($"\n{produits.Count} produit(s).");
    }

    private static void AjouterStock()
    {
        int produitId = LireEntier("Id du produit : ");
        int quantite = LireEntier("Quantité : ");
        int seuil = LireEntier("Seuil d'alerte : ");

        StockBll.Ajouter(new StockItem { ProduitId = produitId, Quantite = quantite, Seuil = seuil });
        Console.WriteLine("Ligne de stock ajoutée avec succès.");
    }

    private static void SupprimerStock()
    {
        int id = LireEntier("Id de la ligne de stock à supprimer : ");
        StockBll.Supprimer(id);
        Console.WriteLine("Ligne de stock supprimée.");
    }

    private static void AjouterProduit()
    {
        Console.Write("Nom : ");
        string nom = Console.ReadLine() ?? "";
        Console.Write("Prix : ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal prix))
            throw new ArgumentException("Le prix saisi n'est pas un nombre valide.");
        Console.Write("Catégorie : ");
        string categorie = Console.ReadLine() ?? "";

        ProduitBll.Ajouter(new Produit { Nom = nom, Prix = prix, Categorie = categorie });
        Console.WriteLine("Produit ajouté avec succès.");
    }

    private static int LireEntier(string invite)
    {
        Console.Write(invite);
        if (!int.TryParse(Console.ReadLine(), out int valeur))
            throw new ArgumentException("Veuillez saisir un nombre entier.");
        return valeur;
    }

    // ------------------------------------------------------------------
    // Alertes de stock faible
    // ------------------------------------------------------------------
    private static void AfficherAlertes()
    {
        var alertes = StockBll.GetAlertes();

        Console.WriteLine($"{"Id",-4}{"Produit",-28}{"Qté",6}{"Seuil",7}");

        foreach (var l in alertes)
        {
            Console.WriteLine(
                $"{l.Id,-4}{l.NomProduit,-28}{l.Quantite,6}{l.Seuil,7}");
        }

        Console.WriteLine($"\n{alertes.Count} produit(s) en stock faible.");
    }

    // ------------------------------------------------------------------
    // Inventaire par produit (mode deconnecte)
    // ------------------------------------------------------------------
    private static void AfficherInventaire()
    {
        var inventaireBll = new InventaireBLL();

        var ds = inventaireBll.ChargerInventaire();

        var produits = ds.Tables["Produits"]!;

        foreach (DataRow p in produits.Rows)
        {
            Console.WriteLine($"{p["Nom"]} ({p["Categorie"]})");

            foreach (DataRow s in p.GetChildRows("FK_Stocks_Produits"))
            {
                Console.WriteLine(
                    $"    Stock #{s["Id"]} : {s["Quantite"]} / seuil {s["Seuil"]}");
            }
        }
    }

    // ------------------------------------------------------------------
    // Statistiques par categorie : calcul fait dans la vue, avec des boucles
    // ------------------------------------------------------------------
    private static void AfficherStatistiques()
    {
        var statistiques = StockBll.StatistiquesParCategorie();

        Console.WriteLine("\nSTATISTIQUES PAR CATÉGORIE");
        Console.WriteLine("--------------------------------------");

        foreach (var stat in statistiques)
        {
            Console.WriteLine($"Catégorie : {stat.Categorie}");
            Console.WriteLine($"Nombre de produits : {stat.NombreProduits}");
            Console.WriteLine($"Quantité totale : {stat.QuantiteTotale}");
            Console.WriteLine("--------------------------------------");
        }
    }
    
}
