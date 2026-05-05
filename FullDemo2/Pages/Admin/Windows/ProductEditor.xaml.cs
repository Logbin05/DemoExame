using FullDemo2.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FullDemo2.Pages.Admin.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditor.xaml
    /// </summary>
    public partial class ProductEditor : Window
    {
        Product context;
        public ProductEditor(Product product)
        {
            InitializeComponent();
            context = product;
            DataContext = product;

            CBCategory.ItemsSource = App.db.Category.ToList();
            CBSupplier.ItemsSource = App.db.Supplier.ToList();
            CBManufacture.ItemsSource = App.db.Manufacture.ToList();
            CBMeasure.ItemsSource = App.db.Measure.ToList();

            if (context.ID == 0)
                Title = "ООО Обувь | Добавление продукта";
            else if (context.ID != 0)
                Title = "ООО Обувь | Редактирование продукта";
        }


        private void BthSave_Click(object sender, RoutedEventArgs e)
        {
            string errorMessage = "";
            if (string.IsNullOrWhiteSpace(context.Article))
                errorMessage += "Заполните артикул.";

            if (string.IsNullOrWhiteSpace(context.Name))
                errorMessage += "Заполните название.";

            if (context.Measure == null)
                errorMessage += "Выберите ед.измерения.";

            if (context.Price < 0)
                errorMessage += "Цена не может быть меньше нуля.";

            if (context.Supplier == null)
                errorMessage += "Выберите постовщика.";

            if (context.Manufacture == null)
                errorMessage += "Выберите производителя.";

            if (context.Category == null)
                errorMessage += "Выберите категорию.";

            if (context.Discount < 0 || context.Discount > 100)
                errorMessage += "Скидка не может меньше нуля,\nи не может быть больше 100.";

            if (context.Amount < 0)
                errorMessage += "Кол-во не может быть меньше нуля.";

            if (string.IsNullOrWhiteSpace(context.Description))
                errorMessage += "Описание не может быть пустым.";

            if (!string.IsNullOrWhiteSpace(errorMessage))
            {
                MessageBox.Show(errorMessage);
                return;
            }

            if (context.ID == 0)
                App.db.Product.Add(context);

            App.db.SaveChanges();
            MessageBox.Show("Данные сохранены");

            this.Close();
        }

        private void BthUploadImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog() { Filter = "Images | *.jpeg; *.png; *.jpg" };
            if (dialog.ShowDialog() != true) return;

            try
            {
                if (File.Exists(context.ImageFullPath))
                    File.Delete(context.ImageFullPath);
                context.Image = $"${Guid.NewGuid()}{System.IO.Path.GetExtension(dialog.FileName)}";
                File.Copy(dialog.FileName, context.ImageFullPath, true);

                DataContext = null;
                DataContext = context;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }
        private void BthClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
