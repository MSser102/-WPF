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
using Обувь_WPF.Models;

namespace Обувь_WPF
{
    public partial class AuthorizationWindow : Window
    {
        Обувь_DBEntities _db = new Обувь_DBEntities();
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void ButtonВойти_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxЛогин.Text))
            {
                MessageBox.Show("Введите логин", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(PasswordBoxПароль.Password))
            {
                MessageBox.Show("Введите пароль", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            var _login = _db.Пользователи.Where(u => u.Логин == TextBoxЛогин.Text).FirstOrDefault();
            if (_login == null)
            {
                MessageBox.Show("Неверный логин", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var _pass = _db.Пользователи.Where(u => u.Пароль == PasswordBoxПароль.Password).FirstOrDefault();
            if (_pass == null)
            {
                MessageBox.Show("Неверный пароль", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectUser._пользователь = _login;
            MainWindow _window = new MainWindow();
            _window.Show();
            this.Close();
        }

        private void TextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            MainWindow _window = new MainWindow();
            _window.Show();
            this.Close();
        }
    }
}
