using Infrastructure.Wpf.Services.Dialogs;
using Infrastructure.Wpf.Services.Notifications;
using RM.Api.Services;
using System;

namespace RM.App.Dependencies.Performers
{
    /// <summary>
    /// Сервисы, используемые моделью представления исполнителей договоров.
    /// </summary>
    public class Services
    {
        /// <summary>
        /// Получает сервис исполнителей договоров.
        /// </summary>
        /// <value>Сервис исполнителей договоров.</value>
        public IPerformerService PerformerService { get; }

        /// <summary>
        /// Получает сервис уведомления пользователя.
        /// </summary>
        /// <value>Сервис уведомления пользователя.</value>
        public INotificationService NotificationService { get; }

        /// <summary>
        /// Получает сервис диалога с пользователем.
        /// </summary>
        /// <value>Сервис диалога с пользователем.</value>
        public IDialogService DialogService { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Services"/>.
        /// </summary>
        /// <param name="performerService">Сервис исполнителей договоров.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        /// <param name="dialogService">Сервис диалога с пользователем.</param>
        public Services(IPerformerService performerService,
                        INotificationService notificationService,
                        IDialogService dialogService)
        {
            PerformerService = performerService
                ?? throw new ArgumentNullException(nameof(performerService));
            NotificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
            DialogService = dialogService
                ?? throw new ArgumentNullException(nameof(dialogService));
        }
    }
}
