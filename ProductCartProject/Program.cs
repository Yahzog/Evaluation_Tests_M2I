using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using ProductCartProject.Services;

IDiscountService discountService = new DiscountService();
CartCalculator calculator = new CartCalculator(discountService);
InvoiceGenerator generator = new InvoiceGenerator(calculator);

List<Product> products = new List<Product>
{
    new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
    new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
};

Console.WriteLine("Génération de la facture...");
generator.GenerateInvoice(products, "WELCOME10", "facture.txt");