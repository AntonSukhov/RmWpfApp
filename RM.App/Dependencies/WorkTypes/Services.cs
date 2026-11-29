using Infrastructure.Wpf.Services.Dialogs;
using Infrastructure.Wpf.Services.Notifications;
using RM.Api.Services;
using System;

namespace RM.App.Dependencies.WorkTypes
{
    /// <summary>
    /// Сервисы, используемые моделью представления видов работ.
    /// </summary>
    public class Services
    {
        /// <summary>
        /// Получает сервис видов работ.
        /// </summary>
        /// <value>Сервис видов работ.</value>
        public IWorkTypeService WorkTypeService { get; }

        /// <summary>
        /// Получает сервис единицы работ.
        /// </summary>
        /// <value>Сервис единицы работ.</value>
        public IWorkUnitService WorkUnitService { get; }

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
        /// <param name="workTypeService">Сервис видов работ.</param>
        /// <param name="workUnitService">Сервис единицы работ.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        /// <param name="dialogService">Сервис диалога с пользователем.</param>
        public Services(IWorkTypeService workTypeService,
                        IWorkUnitService workUnitService,
                        INotificationService notificationService,
                        IDialogService dialogService)
        {
            WorkTypeService = workTypeService
                ?? throw new ArgumentNullException(nameof(workTypeService));
            WorkUnitService = workUnitService
                ?? throw new ArgumentNullException(nameof(workUnitService));
            NotificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
            DialogService = dialogService
                ?? throw new ArgumentNullException(nameof(dialogService));
        }
    }
}
