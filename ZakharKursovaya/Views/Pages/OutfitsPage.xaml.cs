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
    /// Логика взаимодействия для OutfitsPage.xaml
    /// </summary>
    public partial class OutfitsPage : Page
    {
        // Список для хранения текущих сгенерированных вещей
        private List<Items> _currentGeneratedItems = new List<Items>();

        public OutfitsPage()
        {
            InitializeComponent();
        }

        private void GenerateOutfit_Click(object sender, RoutedEventArgs e)
        {
            // Убираем фильтрацию по Size, так как в таблице Items этого поля нет на скриншоте
            var availableItems = App.context.Items.ToList();

            if (availableItems.Count == 0)
            {
                MessageBox.Show("В базе данных нет товаров для подбора.");
                return;
            }

            Random rand = new Random();
            _currentGeneratedItems.Clear();

            // Категории: 1 - Верх, 2 - Низ, 3 - Обувь (проверь ID в своей таблице Categories!)
            int[] essentialCategories = { 1, 2, 3 };

            foreach (var catId in essentialCategories)
            {
                var itemsInCat = availableItems.Where(i => i.CategoryID == catId).ToList();
                if (itemsInCat.Any())
                {
                    var randomItem = itemsInCat[rand.Next(itemsInCat.Count)];
                    _currentGeneratedItems.Add(randomItem);
                }
            }

            OutfitListView.ItemsSource = null;
            OutfitListView.ItemsSource = _currentGeneratedItems;

            // Кнопка сохранения доступна, если что-то сгенерировали
            SaveBtn.IsEnabled = _currentGeneratedItems.Any();
        }

        private void SaveOutfit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Создаем новый объект образа
                Outfits newOutfit = new Outfits
                {
                    UserID = MainWindow.CurrentUser.UserID,
                    Name = $"Образ от {DateTime.Now:dd.MM HH:mm}",
                    CreatedAt = DateTime.Now
                };

                // 2. Добавляем вещи напрямую в коллекцию образа. 
                // EF сам заполнит таблицу OutfitItems в фоне.
                foreach (var item in _currentGeneratedItems)
                {
                    // В EF Many-to-Many связь обычно называется по имени таблицы
                    newOutfit.Items.Add(item);
                }

                App.context.Outfits.Add(newOutfit);
                App.context.SaveChanges();

                MessageBox.Show("Образ успешно сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}