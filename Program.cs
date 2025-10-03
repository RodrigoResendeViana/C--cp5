using Microsoft.EntityFrameworkCore;
using MarketApp;

using var db = new MarketContext();

// Ensure database created
db.Database.EnsureCreated();

Console.WriteLine("Market CRUD with EF Core (SQLite)");

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("1 - List products");
    Console.WriteLine("2 - Add product");
    Console.WriteLine("3 - Update product");
    Console.WriteLine("4 - Delete product");
    Console.WriteLine("0 - Exit");
}

int ReadInt(string prompt)
{
    Console.Write(prompt + ": ");
    var line = Console.ReadLine();
    if (int.TryParse(line, out var v)) return v;
    Console.WriteLine("Valor inválido. Tente novamente.");
    return ReadInt(prompt);
}

void ListProducts()
{
    var products = db.Products.AsNoTracking().OrderBy(p => p.Id).ToList();
    Console.WriteLine($"Found {products.Count} products:\n");
    foreach (var p in products)
    {
        Console.WriteLine($"{p.Id} - {p.Name} | Price: {p.Price:C2} | Stock: {p.Stock}");
    }
}

void AddProduct()
{
    Console.Write("Name: ");
    var name = Console.ReadLine() ?? string.Empty;

    Console.Write("Price: ");
    var price = decimal.TryParse(Console.ReadLine(), out var pr) ? pr : 0m;

    Console.Write("Stock: ");
    var stock = int.TryParse(Console.ReadLine(), out var st) ? st : 0;

    var p = new Product { Name = name, Price = price, Stock = stock };
    db.Products.Add(p);
    db.SaveChanges();
    Console.WriteLine($"Added product with Id {p.Id}");
}

void UpdateProduct()
{
    var id = ReadInt("Product Id");
    var p = db.Products.Find(id);
    if (p == null)
    {
        Console.WriteLine("Not found");
        return;
    }

    Console.Write($"Name ({p.Name}): ");
    var name = Console.ReadLine();

    Console.Write($"Price ({p.Price}): ");
    var price = decimal.TryParse(Console.ReadLine(), out var pr) ? pr : p.Price;

    Console.Write($"Stock ({p.Stock}): ");
    var stock = int.TryParse(Console.ReadLine(), out var st) ? st : p.Stock;

    if (!string.IsNullOrWhiteSpace(name)) p.Name = name;
    p.Price = price;
    p.Stock = stock;

    db.SaveChanges();
    Console.WriteLine("Updated");
}

void DeleteProduct()
{
    var id = ReadInt("Product Id");
    var p = db.Products.Find(id);
    if (p == null)
    {
        Console.WriteLine("Not found");
        return;
    }
    Console.WriteLine($"Are you sure you want to delete '{p.Name}'? (y/N): ");
    var confirm = Console.ReadLine();
    if (!string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Cancelled");
        return;
    }

    db.Products.Remove(p);
    db.SaveChanges();
    Console.WriteLine("Deleted");
}

while (true)
{
    ShowMenu();
    var op = ReadInt("Option");
    switch (op)
    {
        case 0: return;
        case 1: ListProducts(); break;
        case 2: AddProduct(); break;
        case 3: UpdateProduct(); break;
        case 4: DeleteProduct(); break;
        default: Console.WriteLine("Invalid"); break;
    }
}