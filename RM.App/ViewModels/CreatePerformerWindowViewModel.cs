using Infrastructure.Foundation.Commands;
using Infrastructure.Mapping.Interfaces;
using Infrastructure.Mvvm.ViewModels;
using Infrastructure.Wpf.Enums;
using Infrastructure.Wpf.Services.Notifications;
using RM.Api.DTOs.Requests;
using RM.Api.GeneratedApiClients;
using RM.Api.Services;
using RM.App.Extensions;
using RM.App.Models;
using RM.App.Views;
using System;
using System.Security.Principal;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для окна <see cref="CreatePerformerWindow"/>.
    /// </summary>
    /// <remarks>
    /// Окно создается непосредственно для сценария создания исполнителя договоров:
    /// вызов <see cref="IPerformerService.CreateAsync"/> выполняется внутри окна,
    /// чтобы при ошибках валидации введенные данные не терялись.
    /// </remarks>
    public class CreatePerformerWindowViewModel : LoadingViewModelBase
    {
        private readonly IPerformerService _performerService;
        private readonly INotificationService _notificationService;
        private readonly IMapper<Performer, PerformerCreationRequest> _performerMapper;

        /// <summary>
        /// Событие запроса на закрытие диалогового окна.
        /// </summary>
        public event EventHandler RequestClose;

        /// <summary>
        /// Получает заголовок окна.
        /// </summary>
        /// <value>Заголовок окна.</value>
        public string WindowTitle => "Создание исполнителя";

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
        /// Получает сформированный запрос создания исполнителя договоров.
        /// </summary>
        /// <value>Запрос создания исполнителя договоров или <see langword="null"/>, если данные не сформированы.</value>
        public PerformerCreationRequest CreationRequest { get; private set; }

        /// <summary>
        /// Получает признак успешного создания исполнителя договоров через API.
        /// </summary>
        /// <value><see langword="true"/>, если исполнитель создан на сервере; иначе <see langword="false"/>.</value>
        public bool IsCreated { get; private set; }

        /// <summary>
        /// Получает команду сохранения исполнителя договоров.
        /// </summary>
        /// <value>Команда сохранения исполнителя договоров.</value>
        public RelayCommand SavePerformerCommand { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="CreatePerformerWindowViewModel"/>.
        /// </summary>
        /// <param name="performerService">Сервис исполнителей договоров.</param>
        /// <param name="notificationService">Сервис уведомления пользователя.</param>
        /// <param name="performerMapper">Маппер исполнителя договоров в запрос создания.</param>
        public CreatePerformerWindowViewModel(IPerformerService performerService,
                                              INotificationService notificationService,
                                              IMapper<Performer, PerformerCreationRequest> performerMapper)
        {
            _performerService = performerService
                ?? throw new ArgumentNullException(nameof(performerService));
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService));
            _performerMapper = performerMapper
                ?? throw new ArgumentNullException(nameof(performerMapper));

            Performer = new Performer
            {
                Creator = WindowsIdentity.GetCurrent().Name
            };

            SavePerformerCommand = new RelayCommand(ExecuteSavePerformer);
        }

        private async void ExecuteSavePerformer(object obj)
        {
            if (Performer.PassportIssueDate is null || Performer.PassportBirthDate is null)
            {
                _notificationService.Show(
                    "Укажите дату выдачи и дату рождения паспорта исполнителя.",
                    "Ошибка при сохранении исполнителя договоров",
                    icon: NotificationIcon.Information);

                return;
            }

            CreationRequest = _performerMapper.Map(Performer);

            // Исполнитель сразу отправляется на сервер: окно закрывается
            // только при успехе, иначе введенные данные остаются в форме для исправления.
            IsCreated = false;

            IsLoading = true;

            try
            {
                var performerId = await _performerService.CreateAsync(CreationRequest);
                Performer.Id = performerId;

                IsCreated = true;

                RequestClose?.Invoke(this, EventArgs.Empty);
            }
            catch (ApiException exception) when (exception.IsValidationError())
            {
                _notificationService.Show(
                    exception.GetValidationErrorsText(),
                    "Ошибки валидации данных исполнителя договоров",
                    icon: NotificationIcon.Information);
            }
            catch
            {
                _notificationService.Show(
                    "Не удалось создать исполнителя договоров. Попробуйте повторить позже.",
                    "Ошибка при создании исполнителя договоров",
                    icon: NotificationIcon.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}