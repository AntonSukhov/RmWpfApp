﻿using Infrastructure.Foundation.Bindings;
using RM.App.Views;
using System.Reflection;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для окна <see cref="AboutWindow"/>.
    /// </summary>
    public class AboutWindowViewModel : NotifyPropertyChangedValueStoreBase
    {
        public string WindowTitle => "О программе";

        /// <summary>
        /// Получает версию приложения.
        /// </summary>
        /// <value>Строковое представление версии сборки.</value>
        public string AppVersion => Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "не определена";
    }
}
