using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCartProject.Services
{
    public class CartCalculator
    {
        private readonly IDiscountService _discountService;

        public CartCalculator(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        public decimal CalculateTotal(List<Product> products, string discountCode)
        {
            if (products.Count == 0)
            {
                return 0m;
            }

            decimal total = 0m;

            foreach (Product product in products)
            {
                if (product.UnitPrice < 0)
                {
                    throw new ArgumentException("Le prix d'un produit ne peut pas être négatif.");
                }

                if (product.Quantity < 0)
                {
                    throw new ArgumentException("La quantité d'un produit ne peut pas être négative.");
                }

                total += product.UnitPrice * product.Quantity;
            }

            decimal discountRate = _discountService.GetDiscountRate(discountCode);
            decimal discountAmount = total * discountRate;

            return total - discountAmount;
        }
    }
}
