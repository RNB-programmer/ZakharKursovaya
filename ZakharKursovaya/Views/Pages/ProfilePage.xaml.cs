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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            // Берем данные текущего пользователя из MainWindow
            var user = MainWindow.CurrentUser;

            if (user != null)
            {
                FirstNameBox.Text = user.FirstName;
                EmailBox.Text = user.Email;
                SizeBox.Text = user.Size;
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = MainWindow.CurrentUser;

                // Обновляем данные в объекте
                user.FirstName = FirstNameBox.Text;
                user.Size = SizeBox.Text;

                // Сохраняем изменения в базе данных через контекст из App
                App.context.SaveChanges();

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}