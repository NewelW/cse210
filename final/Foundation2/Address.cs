public class Address(string street, string city, string state, string country)
{
    public string _street = street; 
    public string _city = city; 
    public string _state = state; 
    public string _country = country; 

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
