using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main St", 
            "New York", 
            "NY", 
            "USA");

        Customer customer1 = new Customer(
            "George Washington", 
            address1);   

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Shoes", 101, 25.99m, 1));
        order1.AddProduct(new Product("Glasses", 102, 15.50m, 2));
        order1.AddProduct(new Product("Vest", 103, 40.00m, 1));

        Address address2 = new Address(
            "45 Maple Road",
            "Aneheim",
            "California",
            "USA");

        Customer customer2 = new Customer(
            "Taylor Swift", 
            address2);  

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Lipstick", 201, 35.00m, 1));
        order2.AddProduct(new Product("sweater", 202, 8.99m, 3));

        DisplayOrder(order1);
        DisplayOrder(order2);

        static void DisplayOrder(Order order)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Cost: ${order.GetTotalCost():0.00}");
            Console.WriteLine("--------------------------------");
        }
 
    }
}