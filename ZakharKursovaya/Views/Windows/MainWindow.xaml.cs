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
using ZakharKursovaya.Model;
using ZakharKursovaya.Views.Pages;

namespace ZakharKursovaya
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Статическое свойство, чтобы иметь доступ к данным вошедшего пользователя из любой страницы
        public static Users CurrentUser { get; set; }

        // Конструктор по умолчанию
        


        // Конструктор, который мы вызываем из окна логина
        public MainWindow(Users user)
        {
            InitializeComponent();
            CurrentUser = user;

            // Сразу открываем каталог после авторизации
            MainFrame.Navigate(new CatalogPage());
        }

        /// <summary>
        /// Переход в каталог товаров
        /// </summary>
        private void NavCatalog_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage());
        }

        /// <summary>
        /// Переход к просмотру созданных образов
        /// </summary>
        private void NavOutfits_Click(object sender, RoutedEventArgs e)
        {
            // Убедись, что страница OutfitsPage создана в папке Pages
            MainFrame.Navigate(new OutfitsPage()); 
           
        }

        
        private void NavProfile_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProfilePage());
        }


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // Возвращаемся на окно входа
                Views.Windows.LoginWindow login = new Views.Windows.LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}