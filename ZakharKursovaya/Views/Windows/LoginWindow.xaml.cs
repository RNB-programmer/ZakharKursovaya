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
using System.Windows.Shapes;

namespace ZakharKursovaya.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow() => InitializeComponent();

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            var user = App.context.Users.FirstOrDefault(u => u.Email == EmailBox.Text && u.PasswordHash == PassBox.Password);
            if (user != null)
            {
                // Сохраняем текущего пользователя (можно добавить статическое свойство в App)
                MainWindow main = new MainWindow(user);
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверные данные для входа!");
            }
        }
        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            // Создаем экземпляр окна регистрации
            // Убедись, что путь соответствует твоей папке (например, ZakharKursovaya.Views.Windows)
            var regWindow = new RegistrationWindow();

            // Показываем окно регистрации как диалоговое (поверх основного)
            regWindow.ShowDialog();

            // После закрытия окна регистрации фокус вернется сюда, 
            // и пользователь сможет залогиниться под новыми данными
        }
    }
}
// john.doe@email.com hash123
// jane.smith@email.com hash456