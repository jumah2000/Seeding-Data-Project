using SeedingDataProj.Model;

namespace SeedingDataProj.Data;

public static class ProductDataStore
{
    public static List<Product> ProductList = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price= 300000  },
        new Product { Id = 2, Name = "Smartphone", Price= 100000  },
        new Product { Id = 3, Name = "Tablet", Price= 50000  },
        new Product { Id = 4, Name = "Headphones", Price = 20000 },
        new Product { Id = 5, Name = "Keyboard", Price = 15000 },
        new Product { Id = 6, Name = "Mouse", Price = 8000 },
        new Product { Id = 7, Name = "Monitor", Price = 120000 },
        new Product { Id = 8, Name = "Printer", Price = 90000 },
        new Product { Id = 9, Name = "External Hard Drive", Price = 60000 },
        new Product { Id = 10, Name = "USB Flash Drive", Price = 5000 }
    };

}