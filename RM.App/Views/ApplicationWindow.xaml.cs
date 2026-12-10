﻿﻿using RM.App.Properties;
using System;
using System.ComponentModel;
using System.Windows;

namespace RM.App.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class ApplicationWindow : Window
    {
        public ApplicationWindow()
        {
            InitializeComponent();

            SourceInitialized += OnSourceInitialized;
            Closing += OnClosing;
        }

        /// <summary>
        /// Восстанавливает сохраненные размеры и состояние окна.
        /// </summary>
        /// <remarks>
        /// Восстановление выполняется до отображения окна, чтобы не было визуального «прыжка».
        /// Если сохраненных размеров нет либо окно оказалось вне видимой области мониторов
        /// (например, монитор отключен), используются размеры по умолчанию из XAML.
        /// </remarks>
        private void OnSourceInitialized(object sender, EventArgs e)
        {
            Settings settings = Settings.Default;

            if (settings.WindowWidth > 0 && settings.WindowHeight > 0)
            {
                var savedBounds = new Rect(
                    settings.WindowLeft,
                    settings.WindowTop,
                    settings.WindowWidth,
                    settings.WindowHeight);

                if (IsVisibleOnAnyScreen(savedBounds))
                {
                    WindowStartupLocation = WindowStartupLocation.Manual;
                    Left = savedBounds.Left;
                    Top = savedBounds.Top;
                    Width = savedBounds.Width;
                    Height = savedBounds.Height;
                }
            }

            if (Enum.TryParse(settings.WindowState, out WindowState windowState))
            {
                WindowState = windowState;
            }
        }

        /// <summary>
        /// Сохраняет текущие размеры и состояние окна.
        /// </summary>
        private void OnClosing(object sender, CancelEventArgs e)
        {
            Settings settings = Settings.Default;
            Rect bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, Width, Height) : RestoreBounds;

            settings.WindowLeft = bounds.Left;
            settings.WindowTop = bounds.Top;
            settings.WindowWidth = bounds.Width;
            settings.WindowHeight = bounds.Height;
            settings.WindowState = WindowState.ToString();
            settings.Save();
        }

        /// <summary>
        /// Проверяет, попадает ли окно в видимую область какого-либо монитора.
        /// </summary>
        /// <param name="bounds">Границы окна.</param>
        /// <returns><see langword="true"/>, если окно видно хотя бы на одном мониторе.</returns>
        private static bool IsVisibleOnAnyScreen(Rect bounds)
        {
            var screen = new Rect(
                SystemParameters.VirtualScreenLeft,
                SystemParameters.VirtualScreenTop,
                SystemParameters.VirtualScreenWidth,
                SystemParameters.VirtualScreenHeight);

            return screen.IntersectsWith(bounds);
        }
    }
}
