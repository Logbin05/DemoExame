using FullDemo2.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace FullDemo2
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static FullDemo2Entities db = new FullDemo2Entities();
        public static User CurrentUser;
        public static MainWindow inctinse;
    }
}
