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

namespace ZakharKursovaya.Views.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>


    public partial class CatalogPage : Page
    {
        // Основной конструктор (для простого открытия)
        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
        }

        // ДОПОЛНИТЕЛЬНЫЙ конструктор (для перехода из категорий)
        public CatalogPage(int categoryId) : this()
        {
            // Устанавливаем категорию в комбобоксе после загрузки данных
            CategoryCombo.SelectedValue = categoryId;
            UpdateList();
        }

        private void LoadData()
        {
            var categories = App.context.Categories.ToList();
            categories.Insert(0, new Categories { CategoryID = 0, Name = "Все категории" });
            CategoryCombo.ItemsSource = categories;
            CategoryCombo.SelectedIndex = 0;
            UpdateList();
        }

        private void UpdateList()
        {
            var list = App.context.Items.ToList();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                list = list.Where(i => i.Name.ToLower().Contains(SearchBox.Text.ToLower())).ToList();

            if (CategoryCombo.SelectedValue != null && (int)CategoryCombo.SelectedValue != 0)
                list = list.Where(i => i.CategoryID == (int)CategoryCombo.SelectedValue).ToList();

            ItemsList.ItemsSource = list;
        }

        private void FilterChanged(object sender, EventArgs e) => UpdateList();
        private void FilterChanged(object sender, TextChangedEventArgs e) => UpdateList();

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CategoryCombo.SelectedIndex = 0;
            UpdateList();
        }
    }
}