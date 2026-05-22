using System;
using System.Collections.Generic;
class Product
{
    // Properties
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
    // Constructor
    public Product(int id, string name, double price, int stock)
    {
        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }
}

// ProductService class
class ProductService
{
    // List to store products
    private List<Product> products = new List<Product>();

    // Add Product
    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine("Product added successfully!");
    }

    // List Products
    public void ListProducts()
    {
        Console.WriteLine("\nProduct List:");

        foreach (Product p in products)
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Stock: {p.Stock}");
        }
    }

    // Find Product by ID
    public void FindProduct(int id)
    {
        Product found = products.Find(p => p.Id == id);

        if (found != null)
        {
            Console.WriteLine("\nProduct Found:");
            Console.WriteLine($"ID: {found.Id}, Name: {found.Name}, Price: {found.Price}, Stock: {found.Stock}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }
}

// Main class
class Day_3
{
    static void Main(string[] args)
    {
        ProductService service = new ProductService();

        // Adding products
        service.AddProduct(new Product(1, "Laptop", 55000, 10));
        service.AddProduct(new Product(2, "Mouse", 700, 50));
        service.AddProduct(new Product(3, "Keyboard", 1500, 20));

        // Display all products
        service.ListProducts();

        // Find product
        service.FindProduct(2);
    }
}