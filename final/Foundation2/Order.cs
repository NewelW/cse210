public class Order(Customer customer, List<Product> products)
{
    private Customer _customer = customer;
    private List<Product> _products = products;

    public string GetPackingLabel()
    {
        string finalPackingLabel = "Packing Label:";
        foreach (Product product in _products)
        {
            finalPackingLabel += $"\n{product.GetDisplayString()}";
        }
        return finalPackingLabel;
    }
    public string GetShippingLabel()
    {
        return $"Shipping Label:\n{_customer.GetShippingDisplayString()}";
    }

    public double GetTotalOrderCost()
    {
        double totalCost = 0;
        foreach (Product product in _products)
        {
            totalCost += product.GetTotalCost();
        }
        if (_customer.InUSA())
        {
            totalCost += 5;
        } else
        {
            totalCost += 35;
        }
        return Math.Round(totalCost, 2);
    }
}
