using System.Data;
using StockManager.DAL;

namespace StockManager.BLL;

public class InventaireBLL
{
    private readonly InventaireDAL _dal = new();

    public DataSet ChargerInventaire() => _dal.ChargerInventaire();
}