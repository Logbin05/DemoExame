using FullDemo2.Models;
using FullDemo2.Pages.Admin;
using FullDemo2.Pages.Client;
using FullDemo2.Pages.Manager;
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

namespace FullDemo2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
            App.inctinse.Title = "ООО Обувь | Авторизация";
        }

        private void Auth(User user)
        {
            var loggedUser = user;
            App.CurrentUser = loggedUser;

            switch (user.RoleID)
            {
                case 1:
                    NavigationService.Navigate(new ClientPage());
                    break;
                case 2:
                    NavigationService.Navigate(new AdminPage());
                    break;
                case 3:
                    NavigationService.Navigate(new ManagerPage());
                    break;
                default:
                    MessageBox.Show("Неизвестная роль пользователя.");
                    break;
            }
        }

        private void BthAuth_Click(object sender, RoutedEventArgs e)
        {
            var input = TBLogin.Text;
            var password = PBPass.Password;

            var user = App.db.User.FirstOrDefault(x => x.Login == input && x.Password == password);

            try
            {
                Auth(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}");
            }

        }

        private void BthGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestPage());
        }
    }
}
