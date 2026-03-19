using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ZakharKursovaya.Views.Pages
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string pathFromDb = value as string;
            if (string.IsNullOrEmpty(pathFromDb)) return null;

            // 1. Чистим путь от лишних слешей и приводим к системному виду
            string relativePath = pathFromDb.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

            // 2. Склеиваем с путем, где лежит наш .exe (bin/Debug)
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

            // 3. Проверяем, реально ли файл там лежит
            if (File.Exists(fullPath))
            {
                try
                {
                    // Создаем картинку напрямую из файла
                    BitmapImage image = new BitmapImage();
                    image.BeginInit();
                    image.CacheOption = BitmapCacheOption.OnLoad; // Чтобы файл не блокировался системой
                    image.UriSource = new Uri(fullPath);
                    image.EndInit();
                    return image;
                }
                catch
                {
                    return null; // Если файл битый
                }
            }

            return null; // Если файла нет, будет пустая карточка
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}