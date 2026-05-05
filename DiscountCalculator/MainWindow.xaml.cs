using System;
using System.Windows;

namespace DiscountCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            
            string priceText = PriceTextBox.Text;
            string discountText = DiscountTextBox.Text;

           
            if (!decimal.TryParse(priceText, out decimal price) || !decimal.TryParse(discountText, out decimal discount))
            {
                MessageBox.Show("Некорректный ввод. Введите числовые значения цены и процента скидки.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                
                decimal result = DiscountLogic.CalculateDiscountedPrice(price, discount);
                ResultTextBlock.Text = $"Цена со скидкой: {result:C}";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка данных",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Системная ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}