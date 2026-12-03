using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("------------\nOrder 1\n\n");
        Address address1 = new Address("7043 18th Ave NW", "Seattle", "WA 98117", "USA");
        Customer customer1 = new Customer("Jimothy", address1);
        Product product1 = new Product("Legally Distinct M labeled Double Pattie Burger", "BURG02", 8.39, 3);
        Product product2 = new Product("Legally Distinct M labeled Large Fries", "FRY02", 4.99, 5);
        Order order1 = new Order(customer1, [product1, product2]);
        Console.WriteLine($"{order1.GetPackingLabel()}\nTotal Order Cost: {order1.GetTotalOrderCost()}\n\n{order1.GetShippingLabel()}");

        Console.Write("------------\nOrder 2\n\n");

        Address address2 = new Address("3855 Monte Villa Parkway", "Bothell", "WA 98021", "USA");
        Customer customer2 = new Customer("Pajama Sam", address2);
        Product product3 = new Product("Pajama", "JAM01", 21.48, 8);
        Product product4 = new Product("Flashlight", "FLASH2", 9.99, 1);
        Product product5 = new Product("Cape", "CAPEFLKS", 5.99, 5);
        Order order2 = new Order(customer2, [product3, product4, product5]);
        Console.WriteLine($"{order2.GetPackingLabel()}\nTotal Order Cost: {order2.GetTotalOrderCost()}\n\n{order2.GetShippingLabel()}");
    }
}