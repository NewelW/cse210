public class Customer(string name, Address address)
{
    private string _name = name;
    private Address _address = address;

    public bool InUSA()
    {
        return _address.InUSA();
    }
    public string GetShippingDisplayString()
    {
        return $"{_name}\n{_address.GetDisplayString()}";
    }
    public string GetAddressDisplayString()
    {
        return _address.GetDisplayString();
    }
}
