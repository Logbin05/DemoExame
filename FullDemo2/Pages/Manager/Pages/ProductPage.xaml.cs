using FullDemo2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FullDemo2.Pages.Manager.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            App.inctinse.Title = "ООО Обувь | Список продуктов";
            var supplier = App.db.Supplier.ToList();
            supplier.Insert(0, new Supplier { ID = 0, Name = "Все поставщики" });
            CBSort.Items.Add("По умолчанию");
            CBSort.Items.Add("По возрастанию");
            CBSort.Items.Add("По убыванию");
            CBSupplier.ItemsSource = supplier;

            CBSupplier.SelectedIndex = 0;
            CBSort.SelectedIndex = 0;

            Refresh();
        }

        private void Refresh()
        {
            var filtred = App.db.Product.ToList();
            var search = TBSearch.Text;
            var supplier = CBSupplier.SelectedItem as Supplier;
            var sort = CBSort.SelectedIndex;

            if (!string.IsNullOrWhiteSpace(search) == true)
            {
                filtred = filtred.Where(x =>
                    x.Article.Contains(search) ||
                    x.Name.Contains(search) ||
                    x.Description.Contains(search)
                    ).ToList();
            }

            if (supplier == null || supplier.ID != 0)
            {
                filtred = filtred.Where(x => x.SupplierID == supplier.ID).ToList();
            }

            switch (sort)
            {
                case 0:
                    filtred = filtred.ToList();
                    break;
                case 1:
                    filtred = filtred.OrderBy(x => x.Amount).ToList();
                    break;
                case 2:
                    filtred = filtred.OrderByDescending(x => x.Amount).ToList();
                    break;
            }

            LVProudct.ItemsSource = filtred.ToList();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void CBSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }
    }
}
