using RM.Api.Enums;
using System;
using System.Globalization;
using System.Windows.Data;

namespace RM.App.Converters
{
    /// <summary>
    /// Двусторонний конвертер между <see cref="GenderEnum"/> и <see cref="bool"/>.
    /// </summary>
    public class GenderToBooleanConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует значение <see cref="GenderEnum"/> в признак установки переключателя.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is GenderEnum gender
                && TryParseGender(parameter, out var expected)
                && gender == expected;
        }

        /// <summary>
        /// Преобразует признак установки переключателя в значение <see cref="GenderEnum"/>.
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is true && TryParseGender(parameter, out var gender))
            {
                return gender;
            }

            return Binding.DoNothing;
        }

        private static bool TryParseGender(object parameter, out GenderEnum gender)
        {
            gender = default;

            return parameter != null && Enum.TryParse(parameter.ToString(), out gender);
        }
    }
}
