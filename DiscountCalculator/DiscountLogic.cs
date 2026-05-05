using System;

namespace DiscountCalculator
{
    public static class DiscountLogic
    {

        public static decimal CalculateDiscountedPrice(decimal price, decimal discountPercentage)
        {
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price),
                    "Цена не может быть отрицательной.");

            if (discountPercentage < 0 || discountPercentage > 100)
                throw new ArgumentOutOfRangeException(nameof(discountPercentage),
                    "Процент скидки должен находиться в диапазоне от 0 до 100.");

            decimal discountFactor = 1 - (discountPercentage / 100m);
            return price * discountFactor;
        }
    }
}