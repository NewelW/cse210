public class Product(string name, string productID, double price, int quantity)
{
    private string _name = name;
    private string _productID = productID;
    private double _price = price;
    private int _quantity = quantity;

    public double GetTotalCost()
    {
        return _price * _quantity;
    }
    public string GetDisplayString()
    {
        return $@"Product: {_name}
  ProductID: {_productID}
  Product Quantity: {_quantity}
  Price Per Unit: {_price}
  Subtotal: {Math.Round(GetTotalCost(), 2)}";
    }
}
