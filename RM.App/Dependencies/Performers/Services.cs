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
        /// Инициализирует экземпляр <see cref="Services"/>.
        /// </summary>
        /// <param name="performerService">Сервис исполнителей договоров.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        public Services(IPerformerService performerService,
                        INotificationService notificationService)
        {
            PerformerService = performerService
                ?? throw new ArgumentNullException(nameof(performerService));
            NotificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
        }
    }
}
