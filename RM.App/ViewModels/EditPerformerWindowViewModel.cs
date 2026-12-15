using Infrastructure.Foundation.Commands;
using Infrastructure.Mvvm.ViewModels;
using Infrastructure.Wpf.Enums;
using Infrastructure.Wpf.Services.Notifications;
using RM.App.Enums;
using RM.App.Models;
using RM.App.Views;
using System;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для окна <see cref="EditPerformerWindow"/>.
    /// </summary>
    /// <remarks>
    /// Окно используется для просмотра и редактирования существующего исполнителя договоров
    /// (<see cref="DialogMode.Edit"/> / <see cref="DialogMode.View"/>).
    /// Создание нового исполнителя выполняется отдельным окном <see cref="CreatePerformerWindow"/>.
    /// </remarks>
    public class EditPerformerWindowViewModel : LoadingViewModelBase
    {
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Событие запроса на закрытие диалогового окна.
        /// </summary>
        public event EventHandler RequestClose;

        /// <summary>
        /// Получает режим открытия окна.
        /// </summary>
        /// <value>Режим открытия окна.</value>
        public DialogMode DialogMode { get; }

        /// <summary>
        /// Получает заголовок окна в зависимости от режима открытия.
        /// </summary>
        /// <value>Заголовок окна.</value>
        public string WindowTitle => DialogMode == DialogMode.Edit
            ? "Редактирование исполнителя"
            : "Просмотр исполнителя";

        /// <summary>
        /// Получает или задает исполнителя договоров.
        /// </summary>
        /// <value>Исполнитель договоров.</value>
        public Performer Performer
        { 
            get => GetValue<Performer>(); 
            set => SetValue(value); 
        }

        /// <summary>
        /// Получает команду сохранения исполнителя договоров.
        /// </summary>
        /// <value>Команда сохранения исполнителя договоров.</value>
        public RelayCommand SavePerformerCommand { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="EditPerformerWindowViewModel"/>.
        /// </summary>
        /// <param name="dialogMode">Режим открытия окна.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        public EditPerformerWindowViewModel(DialogMode dialogMode,
                                            INotificationService notificationService)
        {
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));

            DialogMode = dialogMode;
            Performer = new Performer();

            SavePerformerCommand = new RelayCommand(ExecuteSavePerformer);
        }

        private void ExecuteSavePerformer(object obj)
        {
            if (Performer.PassportIssueDate is null || Performer.PassportBirthDate is null)
            {
                _notificationService.Show(
                    "Укажите дату выдачи и дату рождения паспорта исполнителя.",
                    "Ошибка при сохранении исполнителя договоров",
                    icon: NotificationIcon.Error);

                return;
            }

            // Режим просмотра не предполагает изменения данных.
            if (DialogMode == DialogMode.View)
            {
                RequestClose?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Заглушка: метод обновления исполнителя договоров в API пока не реализован.
            // После появления метода в API здесь будет выполнен вызов обновления.
            _notificationService.Show(
                "Обновление исполнителя договоров пока не реализовано.",
                WindowTitle,
                icon: NotificationIcon.Error);
        }
    }
}
