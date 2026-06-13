using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Обувь_WPF.Models
{
    public class ТоварыView
    {
        public ТоварыView(Товары товары)
        {
            Артикул = товары.Артикул;
            Название = товары.Название; 
            Цена = товары.Цена;
            Скидка = товары.Скидка; 
            На_складе = товары.На_складе; 
            Описание = товары.Описание; 
            Фото = товары.Фото;
            Единицы_измерения = товары.Единицы_измерения;
            Категории_товаров = товары.Категории_товаров;
            Поставщики = товары.Поставщики;
            Производители = товары.Производители;
            GetBackground();
            GetPhoto();
            GetPrice();
        }

        public string Артикул { get; set; }
        public string Название { get; set; }
        public Nullable<decimal> Цена { get; set; }
        public Nullable<decimal> OldЦена { get; set; }
        public Nullable<int> Скидка { get; set; }
        public Nullable<int> На_складе { get; set; }
        public string Описание { get; set; }
        public string Фото { get; set; }
        public Единицы_измерения Единицы_измерения { get; set; }
        public Категории_товаров Категории_товаров { get; set; }
        public Поставщики Поставщики { get; set; }
        public Производители Производители { get; set; }

        public Brush Background { get; set; }
        private void GetBackground()
        {
            if (На_складе == 0)
            {
                Background = (Brush)new BrushConverter().ConvertFrom("#FF00DDFA");
                return;
            }
            else if (Скидка > 15)
            {
                Background = (Brush)new BrushConverter().ConvertFrom("#2E8B57");
                return;
            }
            else
            {
                Background = Brushes.White;
                return;
            }
        }

        private void GetPhoto()
        {
            if(string.IsNullOrEmpty(Фото) || Фото == "")
            {
                Фото = "/Res/picture.png";
                return;
            }
        }

        private void GetPrice()
        {
            if (Скидка == 0)
                return;
            OldЦена = Цена;
            Цена = OldЦена * (1 - Скидка / 100m);
        }
    }
}
