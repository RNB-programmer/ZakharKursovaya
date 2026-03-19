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
    /// Логика взаимодействия для MyOutfitsPage.xaml
    /// </summary>
    public partial class MyOutfitsPage : Page
    {
        public MyOutfitsPage()
        {
            InitializeComponent();
            LoadOutfits();
        }

        private void LoadOutfits()
        {
            int currentUserId = MainWindow.CurrentUser.UserID;

            // Загружаем только образы текущего пользователя
            // Include(o => o.Items) подтянет список вещей в каждом образе
            var myOutfits = App.context.Outfits
                .Where(o => o.UserID == currentUserId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            OutfitsList.ItemsSource = myOutfits;
        }

        private void DeleteOutfit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить этот образ?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int outfitId = (int)(sender as Button).Tag;
                var outfit = App.context.Outfits.Find(outfitId);

                if (outfit != null)
                {
                    // Очищаем связи с вещами перед удалением образа
                    outfit.Items.Clear();
                    App.context.Outfits.Remove(outfit);
                    App.context.SaveChanges();
                    LoadOutfits();
                }
            }
        }
    }
}