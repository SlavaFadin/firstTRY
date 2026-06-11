using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace firstTRY
{
    public class TovarVM
    {
        public Tovar Source { get; set; }

        public bool HasDiscount => (Source.sale ?? 0) > 0;
        public bool IsHighDiscount => (Source.sale ?? 0) > 15;
        public bool IsOutOfStock => (Source.cont_in_warehouse ?? 0) == 0;

        // Итоговая цена со скидкой
        public decimal FinalPrice => Math.Round((Source.price ?? 0) * (1 - (Source.sale ?? 0) / 100m), 2);

        // Перечёркивание цены если есть скидка
        public TextDecorationCollection Strike => HasDiscount ? TextDecorations.Strikethrough : null;

        // Цвет старой цены: красный если скидка, иначе чёрный
        public Brush PriceColor => HasDiscount ? Brushes.Red : Brushes.Black;

        public BitmapImage Photo
        {
            get
            {
                try
                {
                    var path = (Source.photo ?? "image/picture.png").Replace("./", "");
                    var fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bmp.EndInit();
                    return bmp;
                }
                catch
                {
                    return new BitmapImage(new Uri("pack://application:,,,/image/picture.png"));
                }
            }
        }
    }
}