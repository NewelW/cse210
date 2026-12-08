public class Address(string street, string city, string state, string country)
{
    private string _street = street; 
    private string _city = city; 
    private string _state = state; 
    private string _country = country; 

    public bool InUSA()
    {
        if (_country.Contains("United States") || _country.Contains("US") || _country.Contains("USA"))
        {
            return true;
        }
        return false;
    }
    public string GetDisplayString()
    {
        return $"{_street}\n{_city}, {_state}\n{_country}";
    }
}
