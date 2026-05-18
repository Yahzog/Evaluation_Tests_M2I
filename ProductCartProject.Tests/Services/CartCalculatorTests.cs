using Moq;
using ProductCartProject.Interfaces;
using ProductCartProject.Models;
using ProductCartProject.Services;

namespace ProductCartProjectTests.Services
{
    [TestClass]
    public class CartCalculatorTests
    {
        private Mock<IDiscountService> _discountServiceMock = null!;
        private CartCalculator _cartCalculator = null!;

        [TestInitialize]
        public void Setup()
        {
            _discountServiceMock = new Mock<IDiscountService>();
            _cartCalculator = new CartCalculator(_discountServiceMock.Object);
        }

        [TestMethod]
        public void CalculateTotal_WithEmptyCart_ReturnsZero()
        {
            List<Product> products = new List<Product>();

            decimal total = _cartCalculator.CalculateTotal(products, "");

            Assert.AreEqual(0m, total);
        }
        
        [TestMethod]
        public void CalculateTotal_WithEmptyCart_DoesNotCallDiscountService()
        {
            List<Product> products = new List<Product>();

            decimal total = _cartCalculator.CalculateTotal(products, "WELCOME10");

            Assert.AreEqual(0m, total);
            _discountServiceMock.Verify(
                service => service.GetDiscountRate(It.IsAny<string>()),
                Times.Never);
        }

        [TestMethod]
        public void CalculateTotal_WithoutDiscount_ReturnsCorrectTotal()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
                new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
            };

            _discountServiceMock
                .Setup(service => service.GetDiscountRate(""))
                .Returns(0m);

            decimal total = _cartCalculator.CalculateTotal(products, "");

            Assert.AreEqual(100m, total);
        }

        [TestMethod]
        public void CalculateTotal_WithWelcome10Discount_AppliesTenPercentDiscount()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
                new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
            };

            _discountServiceMock
                .Setup(service => service.GetDiscountRate("WELCOME10"))
                .Returns(0.10m);

            decimal total = _cartCalculator.CalculateTotal(products, "WELCOME10");

            Assert.AreEqual(90m, total);
        }
        
        [TestMethod]
        public void CalculateTotal_WithWVIP20Discount_AppliesTwentyPercentDiscount()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 },
                new Product { Name = "Souris", UnitPrice = 25m, Quantity = 2 }
            };

            _discountServiceMock
                .Setup(service => service.GetDiscountRate("VIP20"))
                .Returns(0.20m);

            decimal total = _cartCalculator.CalculateTotal(products, "VIP20");

            Assert.AreEqual(80m, total);
        }
        
        [TestMethod]
        public void CalculateTotal_WithDiscountCode_CallsDiscountServiceWithSameCode()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = 50m, Quantity = 1 }
            };

            _discountServiceMock
                .Setup(service => service.GetDiscountRate("WELCOME10"))
                .Returns(0.10m);

            _cartCalculator.CalculateTotal(products, "WELCOME10");

            _discountServiceMock.Verify(
                service => service.GetDiscountRate("WELCOME10"),
                Times.Once);
        }
        

        [TestMethod]
        public void CalculateTotal_WithNegativeUnitPrice_ThrowsArgumentException()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = -50m, Quantity = 1 }
            };

            Assert.Throws<ArgumentException>(() => _cartCalculator.CalculateTotal(products, ""));
        }

        [TestMethod]
        public void CalculateTotal_WithNegativeQuantity_ThrowsArgumentException()
        {
            List<Product> products = new List<Product>
            {
                new Product { Name = "Clavier", UnitPrice = 50m, Quantity = -1 }
            };

            Assert.Throws<ArgumentException>(() => _cartCalculator.CalculateTotal(products, ""));
        }
    }
}