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
using ZakharKursovaya.Model;

namespace ZakharKursovaya.Views.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow() => InitializeComponent();

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EmailBox.Text) || string.IsNullOrWhiteSpace(PassBox.Password))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            if (App.context.Users.Any(u => u.Email == EmailBox.Text))
            {
                MessageBox.Show("Пользователь с таким Email уже существует!");
                return;
            }

            try
            {
                Users newUser = new Users
                {
                    FirstName = NameBox.Text,
                    Email = EmailBox.Text,
                    PasswordHash = PassBox.Password, // В реальных проектах пароль хешируется
                    Size = SizeBox.Text,
                    
                };

                App.context.Users.Add(newUser);
                App.context.SaveChanges();

                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}