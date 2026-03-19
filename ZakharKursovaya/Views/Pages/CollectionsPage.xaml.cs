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

namespace ZakharKursovaya.Views.Pages
{
    /// <summary>
    /// Логика взаимодействия для CollectionsPage.xaml
    /// </summary>
    public partial class CollectionsPage : Page
    {
        public CollectionsPage()
        {
            InitializeComponent();
            // Берем данные из таблицы Categories, которая точно есть в БД
            CollectionsList.ItemsSource = App.context.Categories.ToList();
        }

        private void ViewCategoryItems_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                int categoryId = (int)button.Tag;

                // Переходим на страницу каталога и передаем ID категории
                // Для этого нам нужно немного доработать конструктор CatalogPage
                NavigationService.Navigate(new CatalogPage(categoryId));
            }
        }
    }
}