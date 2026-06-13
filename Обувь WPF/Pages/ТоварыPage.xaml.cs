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
using Обувь_WPF.Models;

namespace Обувь_WPF.Pages
{
    public partial class ТоварыPage : Page
    {
        Обувь_DBEntities _db = new Обувь_DBEntities();
        public ТоварыPage()
        {
            InitializeComponent();
            DataLoad();
        }

        private void DataLoad()
        {
            var товары = _db.Товары.ToList();
            List<ТоварыView> товарыView = new List<ТоварыView>();
            foreach (var т in товары)
            {
                товарыView.Add(new ТоварыView(т));
            }
            ProductList.ItemsSource = товарыView;
        }
    }
}
