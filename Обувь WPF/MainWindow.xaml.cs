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

namespace Обувь_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.ТоварыPage());
            ManagerNavigate.MainFrame = MainFrame;
            if(SelectUser._пользователь != null)
                TextBlockФИО.Text = $"{SelectUser._пользователь.Фамилия} {SelectUser._пользователь.Имя} {SelectUser._пользователь.Отчество}";
        }

        private void ButtonВыйти_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationWindow _window = new AuthorizationWindow();
            _window.Show();
            SelectUser._пользователь = null;
            this.Close();
        }
    }
}
