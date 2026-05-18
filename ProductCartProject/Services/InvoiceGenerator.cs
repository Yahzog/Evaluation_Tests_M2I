using ProductCartProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCartProject.Services
{
    public class InvoiceGenerator
    {
        private readonly CartCalculator _cartCalculator;

        public InvoiceGenerator(CartCalculator cartCalculator)
        {
            _cartCalculator = cartCalculator;
        }

        public void GenerateInvoice(
            List<Product> products,
            string discountCode,
            string filePath)
        {
            decimal total = _cartCalculator.CalculateTotal(products, discountCode);

            List<string> lines = new List<string>();

            lines.Add("FACTURE");
            lines.Add("-------");

            foreach (Product product in products)
            {
                lines.Add($"{product.Name} - {product.Quantity} x {product.UnitPrice} €");
            }

            lines.Add("-------");
            lines.Add($"Code promo : {discountCode}");
            lines.Add($"Total : {total} €");

            File.WriteAllLines(filePath, lines);
        }
    }
}
