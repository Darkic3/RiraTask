
using RiraTask.Models;
using RiraTask.Enums;

namespace RiraTask.Services;

public class ProductService
{
   public IEnumerable<Product> GetProductsByCategory(IEnumerable<Product> products, Categories category)
   {
      return products
      .Where(p => p.Category == category);
   }

   public decimal GetTotalPrice(List<Product> products)
   {
      return products
      .Sum(p => p.Price);
   }

   public decimal GetAveragePrice(List<Product> products)
   {
      return products
      .Average(p => p.Price);
   }

   public Product? GetMostExpensiveProduct(List<Product> products)
   {
      return products
      .OrderByDescending(p => p.Price)
      .FirstOrDefault();
   }

   public IEnumerable<IGrouping<Categories, Product>> GroupProductsByCategory(List<Product> products)
   {
      return products
      .GroupBy(p => p.Category);
   }

}


// GroupProductsByCategory()