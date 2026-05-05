using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using DiscountCalculator;

namespace DiscountCalculator.Tests
{
    [TestClass]
    public class DiscountLogicTests
    {
        
        [TestMethod]
        public void CalculateDiscountedPrice_ValidInput_ReturnsCorrectValue()
        {
           
            decimal price = 100;
            decimal discount = 10;
            decimal expected = 90;

         
            decimal actual = DiscountLogic.CalculateDiscountedPrice(price, discount);

           
            Assert.AreEqual(expected, actual);
        }

     
        [TestMethod]
        public void CalculateDiscountedPrice_ZeroDiscount_ReturnsSamePrice()
        {
            decimal price = 50;
            decimal discount = 0;
            decimal expected = 50;

            decimal actual = DiscountLogic.CalculateDiscountedPrice(price, discount);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void CalculateDiscountedPrice_100PercentDiscount_ReturnsZero()
        {
            decimal price = 200;
            decimal discount = 100;
            decimal expected = 0;

            decimal actual = DiscountLogic.CalculateDiscountedPrice(price, discount);

            Assert.AreEqual(expected, actual);
        }


        [TestMethod]
        public void CalculateDiscountedPrice_NegativePrice_ThrowsArgumentOutOfRangeException()
        {
            decimal price = -10;
            decimal discount = 20;

            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => DiscountLogic.CalculateDiscountedPrice(price, discount));
            StringAssert.Contains(ex.Message, "отрицательной");
        }

        [TestMethod]
        public void CalculateDiscountedPrice_NegativeDiscount_ThrowsArgumentOutOfRangeException()
        {
            decimal price = 100;
            decimal discount = -5;

            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => DiscountLogic.CalculateDiscountedPrice(price, discount));
            StringAssert.Contains(ex.Message, "от 0 до 100");
        }


        [TestMethod]
        public void CalculateDiscountedPrice_DiscountOver100_ThrowsArgumentOutOfRangeException()
        {
            decimal price = 100;
            decimal discount = 150;

            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => DiscountLogic.CalculateDiscountedPrice(price, discount));
            StringAssert.Contains(ex.Message, "от 0 до 100");
        }

        [TestMethod]
        public void CalculateDiscountedPrice_PriceZero_Valid()
        {
            decimal price = 0;
            decimal discount = 50;
            decimal expected = 0;

            decimal actual = DiscountLogic.CalculateDiscountedPrice(price, discount);

            Assert.AreEqual(expected, actual);
        }
    }
}