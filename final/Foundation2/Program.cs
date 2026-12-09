using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("6463 S Warwickshire Avenue", "Boise", "Idaho", "USA");

        Customer customer1 = new Customer("Spencer Earl", address1);

        Order order1 = new Order(customer1);

        Product product1 = new Product("Grapes", "010231", 3.50, 4);
        Product product2 = new Product("Apples", "023102", 3.00, 6);
        Product product3 = new Product("Bananas", "104302", 1.75, 8);

        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order1.AddProduct(product3);

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine($"${order1.GetTotalCost():F2}");

        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine();

        Address address2 = new Address("240 Richmond St W", "Toronto", "Ontario", "Canada");

        Customer customer2 = new Customer("Spencer Lynn", address2);

        Order order2 = new Order(customer2);

        Product product4 = new Product("Cereal", "102304", 3.50, 4);
        Product product5 = new Product("Jerky", "102230", 3.00, 6);
        Product product6 = new Product("Milk", "431758", 1.75, 8);

        order2.AddProduct(product4);
        order2.AddProduct(product5);
        order2.AddProduct(product6);

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine($"${order2.GetTotalCost():F2}");

        Console.WriteLine(order2.GetShippingLabel());
    }
}