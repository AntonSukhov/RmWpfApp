using Infrastructure.Mapping.Interfaces;
using Infrastructure.Wpf.Services.Notifications;
using RM.Api.DTOs.Requests;
using RM.Api.Services;
using RM.App.Models;
using RM.App.ViewModels;
using System;

namespace RM.App.Factories
{
    /// <summary>
    /// Реализация фабрики модели представления <see cref="CreatePerformerWindowViewModel"/>.
    /// </summary>
    public class CreatePerformerWindowViewModelFactory : ICreatePerformerWindowViewModelFactory
    {
        private readonly IPerformerService _performerService;
        private readonly INotificationService _notificationService;
        private readonly IMapper<Performer, PerformerCreationRequest> _performerMapper;

        /// <summary>
        /// Инициализирует экземпляр <see cref="CreatePerformerWindowViewModelFactory"/>.
        /// </summary>
        /// <param name="performerService">Сервис исполнителей договоров.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        /// <param name="performerMapper">Маппер исполнителя договоров в запрос создания.</param>
        public CreatePerformerWindowViewModelFactory(IPerformerService performerService,
                                                     INotificationService notificationService,
                                                     IMapper<Performer, PerformerCreationRequest> performerMapper)
        {
            _performerService = performerService
                ?? throw new ArgumentNullException(nameof(performerService));
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
            _performerMapper = performerMapper
                ?? throw new ArgumentNullException(nameof(performerMapper));
        }

        /// <inheritdoc/>
        public CreatePerformerWindowViewModel Create() =>
            new CreatePerformerWindowViewModel(_performerService,
                                               _notificationService,
                                               _performerMapper);
    }
}