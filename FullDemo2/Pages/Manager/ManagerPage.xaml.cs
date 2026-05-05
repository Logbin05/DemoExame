using FullDemo2.Pages.Manager.Pages;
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

namespace FullDemo2.Pages.Manager
{
    /// <summary>
    /// Логика взаимодействия для ManagerPage.xaml
    /// </summary>
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();
            App.inctinse.Title = "ООО Обувь | Админ панель";
            UserName.Text = $"{App.CurrentUser.FullName}";
            MainFrame.Navigate(new ProductPage());
        }

        private void BthLogOut_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            NavigationService.Navigate(new AuthPage());
        }

        private void BthOrder_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderPage());

        }

        private void BthProduct_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductPage());
        }
    }
}
