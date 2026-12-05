
public class Product
{
    private string _name;
    private int _id;
    private int _price;
    private int _quantity;

    private decimal _pricePerUnit;

    public Product(string name, int id, decimal pricePerUnit, int quantity)
    {
        _name = name;
        _id = id;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetId()
    {
        return _id;
    }

    public decimal GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }
}
