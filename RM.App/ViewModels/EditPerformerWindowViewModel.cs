using Infrastructure.Mvvm.ViewModels;
using RM.App.Enums;
using RM.App.Views;
using System;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для окна <see cref="EditPerformerWindow"/>.
    /// </summary>
    public class EditPerformerWindowViewModel : LoadingViewModelBase
    {
        /// <summary>
        /// Событие запроса на закрытие диалогово окна.
        /// </summary>
        public event EventHandler RequestClose;

        /// <summary>
        /// Получает режим открытия окна.
        /// </summary>
        /// <value>Режим открытия окна.</value>
        public DialogMode DialogMode { get; }

        /// <summary>
        /// Получает признак работы с существующей записью.
        /// </summary>
        /// <value><see langword="true"/>, если окно открыто для редактирования или просмотра существующей записи,
        /// иначе <see langword="false"/> — окно открыто для создания новой записи.</value>
        public bool IsExistingRecord => DialogMode == DialogMode.Edit || DialogMode == DialogMode.View;

        /// <summary>
        /// Получает заголовок окна в зависимости от режима открытия.
        /// </summary>
        /// <value>Заголовок окна.</value>
        public string WindowTitle => DialogMode == DialogMode.Edit
            ? "Редактирование исполнителя"
            : DialogMode == DialogMode.Create ? "Создание исполнителя" : "Просмотр исполнителя";

        /// <summary>
        /// Инициализирует экземпляр <see cref="EditPerformerWindowViewModel"/>.
        /// </summary>
        /// <param name="dialogMode">Режим открытия окна.</param>
        public EditPerformerWindowViewModel(DialogMode dialogMode)
        {
            DialogMode = dialogMode;
        }
    }
}
