using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace PZ_14_Navigation_Omel.Converters
{
    /// <summary>
    /// превроащение bool в статус для карточки
    /// </summary>
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool done = value is bool b && b;
            return done ? "Пройдено" : "Не пройдено";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //без обратного преобразования 
            throw new NotSupportedException();
        }
    }
}
