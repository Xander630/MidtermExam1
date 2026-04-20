using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace MidtermExam1234
{
    public class PosProduct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Image Image { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public static class PosCatalog
    {
        private static readonly List<PosProduct> Products = new List<PosProduct>
        {
            new PosProduct { Id = 1, Name = "Pizza 1", Price = 180m },
            new PosProduct { Id = 2, Name = "Pizza 2", Price = 185m },
            new PosProduct { Id = 3, Name = "Pizza 3", Price = 190m },
            new PosProduct { Id = 4, Name = "Pizza 4", Price = 195m },
            new PosProduct { Id = 5, Name = "Pizza 5", Price = 200m },
            new PosProduct { Id = 6, Name = "Pizza 6", Price = 205m },
            new PosProduct { Id = 7, Name = "Pizza 7", Price = 210m },
            new PosProduct { Id = 8, Name = "Pizza 8", Price = 215m },
            new PosProduct { Id = 9, Name = "Pizza 9", Price = 220m },
            new PosProduct { Id = 10, Name = "Pizza 10", Price = 225m },
            new PosProduct { Id = 11, Name = "Pizza 11", Price = 230m },
            new PosProduct { Id = 12, Name = "Pizza 12", Price = 235m }
        };

        public static List<PosProduct> GetProducts()
        {
            return Products.OrderBy(p => p.Id).ToList();
        }

        public static PosProduct GetProduct(int id)
        {
            return Products.FirstOrDefault(p => p.Id == id);
        }

        public static void UpdateProduct(int id, string name, decimal price, Image image)
        {
            var product = GetProduct(id);
            if (product == null)
            {
                return;
            }

            product.Name = name;
            product.Price = price;
            product.Image = image;
        }
    }
}
