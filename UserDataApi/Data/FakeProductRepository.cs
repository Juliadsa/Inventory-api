using UserDataApi.Models;

namespace UserDataApi.Data
{
    public static class FakeProductRepository
    {
            public static List<Product> Users { get; set; } = new List<Product>
        {
            new Product { Id = 1, Name = "Maria Julia", Email = "mariajulia@email.com" },
            new Product { Id = 2, Name = "Ana Silva", Email = "ana@email.com" }
        };
        }
    }

