using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using ProductCartProject.Services;

namespace ProductCartProjectTests.Services;

[TestClass]
public class InvoiceGeneratorTests
{
    private string _filePath = null!;
    private InvoiceGenerator _invoiceGenerator = null!;

    [TestInitialize]
    public void Setup()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"invoice-{Guid.NewGuid()}.txt");

        IDiscountService discountService = new DiscountService();
        CartCalculator cartCalculator = new CartCalculator(discountService);
        _invoiceGenerator = new InvoiceGenerator(cartCalculator);
    }
    
    // Suppression du fichier de test après chaque test
    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    [TestMethod]
    public void GenerateInvoice_CreatesInvoiceFile()
    {
        List<Product> products = new List<Product>
        {
            new() { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new() { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "WELCOME10", _filePath);

        Assert.IsTrue(File.Exists(_filePath));
    }

    [TestMethod]
    public void GenerateInvoice_FileContainsProductNames()
    {
        List<Product> products = new List<Product>
        {
            new() { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new() { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "WELCOME10", _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(content, "Clavier");
        StringAssert.Contains(content, "Souris");
    }

    [TestMethod]
    public void GenerateInvoice_FileContainsCalculatedTotal()
    {
        List<Product> products = new List<Product>
        {
            new() { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new() { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "WELCOME10", _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(content, "Total : 90");
    }

    [TestMethod]
    public void GenerateInvoice_FileContainsDiscountCode()
    {
        List<Product> products = new List<Product>
        {
            new() { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new() { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "WELCOME10", _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(content, "Code promo : WELCOME10");
    }
    
    [TestMethod]
    public void GenerateInvoice_WithoutDiscountCode_FileContainsTotalWithoutDiscount()
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "", _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(content, "Total : 100");
    }
    
    [TestMethod]
    public void GenerateInvoice_WithVip20Discount_FileContainsTotalWithTwentyPercentDiscount()
    {
        List<Product> products = new List<Product>
        {
            new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
            new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
        };

        _invoiceGenerator.GenerateInvoice(products, "VIP20", _filePath);

        string content = File.ReadAllText(_filePath);

        StringAssert.Contains(content, "Code promo : VIP20");
        StringAssert.Contains(content, "Total : 80");
    }
}