using Infrastructure.Wpf.Services.Notifications;
using RM.App.Enums;
using RM.App.ViewModels;
using System;

namespace RM.App.Factories
{
    /// <summary>
    /// Реализация фабрики модели представления <see cref="EditPerformerWindowViewModel"/>.
    /// </summary>
    public class EditPerformerWindowViewModelFactory : IEditPerformerWindowViewModelFactory
    {
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Инициализирует экземпляр <see cref="EditPerformerWindowViewModelFactory"/>.
        /// </summary>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        public EditPerformerWindowViewModelFactory(INotificationService notificationService)
        {
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
        }

        /// <inheritdoc/>
        public EditPerformerWindowViewModel Create(DialogMode dialogMode) =>
            new EditPerformerWindowViewModel(dialogMode,
                                             _notificationService);
    }
}
