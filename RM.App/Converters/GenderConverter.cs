using RM.Api.Enums;
using System;
using System.Globalization;
using System.Windows.Data;

namespace RM.App.Converters
{
    /// <summary>
    /// Конвертер значения <see cref="GenderEnum"/>.
    /// </summary>
    public class GenderConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение <see cref="GenderEnum"/> в строковое представление.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is GenderEnum gender)
            {
                switch (gender)
                {
                    case GenderEnum.Male:
                        return "Мужской";
                    case GenderEnum.Female:
                        return "Женский";
                    default:
                        return string.Empty;
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Не поддерживается: конвертер используется только для прямого преобразования из модели в представление.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}