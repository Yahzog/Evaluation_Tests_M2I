using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using ProductCartProject.Services;
using System.Diagnostics;

namespace ProductCartProjectTests.Services;

[TestClass]
public class CartCalculatorPerformanceTests
{
    [TestMethod]
    public void CalculateTotal_WithLargeCart_CompletesUnderOneSecond()
    {
        IDiscountService discountService = new DiscountService();
        CartCalculator cartCalculator = new CartCalculator(discountService);

        List<Product> products = new List<Product>();

        for (int i = 0; i < 100_000; i++)
        {
            products.Add(new Product
            {
                Name = $"Produit {i}",
                UnitPrice = 10m,
                Quantity = 2
            });
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        decimal total = cartCalculator.CalculateTotal(products, "WELCOME10");

        stopwatch.Stop();

        Assert.AreEqual(1_800_000m, total);
        Assert.IsLessThan( 1000, 
            stopwatch.ElapsedMilliseconds, $"Le calcul a pris trop de temps : {stopwatch.ElapsedMilliseconds} ms");
    }
}
