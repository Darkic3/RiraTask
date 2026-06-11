using RiraTask.Models;
using RiraTask.Services;
using RiraTask.Enums;

// ========================Defining task products========================
var products = new List<Product>
{
    new Product
    {
        Id = 1,
        Name = "Product A",
        Category = Categories.Category1,
        Price = 100
    },

    new Product
    {
        Id = 2,
        Name = "Product B",
        Category = Categories.Category1,
        Price = 150
    },

    new Product
    {
        Id = 3,
        Name = "Product C",
        Category = Categories.Category2,
        Price = 120
    },

    new Product
    {
        Id = 4,
        Name = "Product D",
        Category = Categories.Category3,
        Price = 200
    },

    new Product
    {
        Id = 5,
        Name = "Product E",
        Category = Categories.Category1,
        Price = 80
    }
};

// ========================Defining product Service ========================

var productService = new ProductService();


// =========================================Tasks========================================
// ====== Task 1: Retrieve all products in 1Category ======
// using product Service for getting products by the category
var category1Products =
    productService.GetProductsByCategory(
        products,
        Categories.Category1
    );

Console.WriteLine("Task 1 - Category1 Products:");

foreach (var product in category1Products)
{
    Console.WriteLine(product.Name);
}

// ====== Task 2: Find the product with the highest price ======
var mostExpensiveProduct = productService.GetMostExpensiveProduct(
    products
);
Console.WriteLine($"Task 2 - The Most Expensive Product: {mostExpensiveProduct?.Name}");


// ====== Task 3: Calculating the total price of all products ======
var totalPrice = productService.GetTotalPrice(products);
Console.WriteLine($"Task 3 - Total Price Of All Products : {totalPrice}");

// ====== Task 4: Grouping products by category ======
var productGroups = productService.GroupProductsByCategory(products);
Console.WriteLine("Task 4 - Grouping products by category :");

foreach(var group in productGroups)
{
    Console.WriteLine($"Category: {group.Key}");
    foreach(var product in group)
    {
        Console.WriteLine($" - {product.Name}");
    }
}


// ====== Task 5: Average product price ======
var averagePrice = productService.GetAveragePrice(products);
Console.WriteLine($"Task 5 - Average Product Price : {averagePrice}");