using GenericRepository.Core.Models;
using GenericRepository.Core.Repositories;

var customerRepo = new InMemoryRepository<Customer>();
var productRepo = new InMemoryRepository<Product>();

// Customers
customerRepo.Add(new Customer("John Smith", "john@example.com"));
customerRepo.Add(new Customer( "Jane Doe", "jane@example.com"));
customerRepo.Add(new Customer( "Bob Jones", "bob@example.com"));

// Products
productRepo.Add(new Product("Laptop", 999.99m));
productRepo.Add(new Product( "Mouse", 29.99m));
productRepo.Add(new Product( "Keyboard", 49.99m));

Console.WriteLine($"=== Customers ===");
foreach (var customer in customerRepo.GetAll())
{
    Console.WriteLine($"{customer.Id} - {customer.Name} ({customer.Email})");
}
Console.WriteLine($"");
var customer2 = customerRepo.GetById(2);
Console.WriteLine($"GetById(2): {customer2.Name}");
Console.WriteLine($"Delete(2): {customerRepo.Delete(customer2)}");
Console.WriteLine($"After delete:");
foreach (var customer in customerRepo.GetAll())
{
    Console.WriteLine($"{customer.Id} - {customer.Name} ({customer.Email})");
}
Console.WriteLine($"");
Console.WriteLine($"=== Products === ");
foreach (var product in productRepo.GetAll())
{
    Console.WriteLine($"{product.Id} - {product.Name} (£{product.Price:F2})");
}
Console.WriteLine($"");
var laptop = productRepo.GetById(1);
var keyboard = productRepo.GetById(3);
Console.WriteLine($"GetById(1): {laptop.Name}");
Console.WriteLine($"Delete(3): {productRepo.Delete(keyboard)}");
Console.WriteLine($"After delete:");
foreach (var product in productRepo.GetAll())
{
    Console.WriteLine($"{product.Id} - {product.Name} (£{product.Price:F2})");
}