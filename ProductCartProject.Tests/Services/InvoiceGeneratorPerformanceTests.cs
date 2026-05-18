using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using ProductCartProject.Services;
using System.Diagnostics;

namespace ProductCartProjectTests.Services;

[TestClass]
public class InvoiceGeneratorPerformanceTests
{
    private string _filePath = null!;

    [TestInitialize]
    public void Setup()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"invoice-performance-{Guid.NewGuid()}.txt");
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    [TestMethod]
    public void GenerateInvoice_WithLargeCart_CompletesUnderTwoSeconds()
    {
        IDiscountService discountService = new DiscountService();
        CartCalculator cartCalculator = new CartCalculator(discountService);
        InvoiceGenerator invoiceGenerator = new InvoiceGenerator(cartCalculator);

        List<Product> products = new List<Product>();

        for (int i = 0; i < 10_000; i++)
        {
            products.Add(new Product
            {
                Name = $"Produit {i}",
                UnitPrice = 10m,
                Quantity = 1
            });
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        invoiceGenerator.GenerateInvoice(products, "VIP20", _filePath);

        stopwatch.Stop();

        Assert.IsTrue(File.Exists(_filePath));
        Assert.IsLessThan( 2000,
            stopwatch.ElapsedMilliseconds, $"La génération de facture a pris trop de temps : {stopwatch.ElapsedMilliseconds} ms");
    }
}
    
