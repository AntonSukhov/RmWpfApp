using Infrastructure.Foundation.Commands;
using Infrastructure.Mvvm.ViewModels;
using Infrastructure.Wpf.Enums;
using RM.Api.DTOs.Requests;
using RM.App.Dependencies.Performers;
using RM.App.Extensions;
using RM.App.Models;
using RM.App.Views;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для представления <see cref="PerformersView"/>.
    /// </summary>
    public class PerformersViewModel : LoadingViewModelBase
    {
        private readonly Container _container;

        /// <summary>
        /// Получает исполнителей договоров.
        /// </summary>
        /// <value>Исполнители договоров.</value>
        public ObservableCollection<Performer> Performers { get; }

        /// <summary>
        /// Получает или задает выбранного исполнителя договора.
        /// </summary>
        /// <value>Выбранный исполнитель договора.</value>
        public Performer SelectedPerformer
        {
            get => GetValue<Performer>();
            set
            {
                SetValue(value);
                DeletePerformerCommand?.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Получает команду перезагрузки списка исполнителей договоров из сервиса.
        /// </summary>
        /// <value>Команда перезагрузки списка исполнителей договоров.</value>
        public RelayCommand ReloadPerformersCommand { get; }

        /// <summary>
        /// Получает команду создания исполнителя договоров.
        /// </summary>
        /// <value>Команда создания исполнителя договоров.</value>
        public RelayCommand CreatePerformerCommand { get; }

        /// <summary>
        /// Получает команду удаления исполнителя договора.
        /// </summary>
        /// <value>Команда удаления исполнителя договора.</value>
        public RelayCommand DeletePerformerCommand { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformersViewModel"/>.
        /// </summary>
        /// <param name="container">Контейнер зависимостей исполнителей договоров.</param>
        public PerformersViewModel(Container container)
        {
            _container = container
                ?? throw new ArgumentNullException(nameof(container));

            Performers = new ObservableCollection<Performer>();

            ReloadPerformersCommand = new RelayCommand(ExecuteReloadPerformers);
            CreatePerformerCommand = new RelayCommand(ExecuteCreatePerformer);
            DeletePerformerCommand = new RelayCommand(ExecuteDeletePerformer,
                CanExecuteDeletePerformer);
        }

        private async void ExecuteReloadPerformers(object obj) => await LoadPerformersAsync();

        private async Task LoadPerformersAsync()
        {
            IsLoading = true;

            try
            {
                var pageOptions = new PageOptionsRequest { PageNumber = 1, PageSize = 1000 };
                var performerDtos = await _container.Services.PerformerService.GetAllAsync(pageOptions);

                Performers.Clear();

                foreach (var item in performerDtos)
                {
                    var performer = _container.Mappers.PerformerMapper.Map(item);

                    Performers.Add(performer);
                }
            }
            catch
            {
                _container.Services.NotificationService.Show(
                    "Не удалось загрузить исполнителей договоров. Попробуйте повторить позже.",
                    "Ошибка при загрузке исполнителей договоров",
                    icon: NotificationIcon.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteCreatePerformer(object obj)
        {
            var viewModel = _container.Factories.CreatePerformerWindowViewModelFactory.Create();

            // Создание исполнителя выполняется в самом окне: при ошибках валидации
            // окно остается открытым и введенные данные не теряются.
            if (_container.Services.DialogService.Show(viewModel) == DialogResult.Confirmed
                && viewModel.IsCreated)
            {
                var performer = viewModel.Performer;

                Performers.Add(performer);
            }
        }

        private async void ExecuteDeletePerformer(object obj)
        {
            var performerName = GetPerformerName(SelectedPerformer);

            if (_container.Services.NotificationService.Show(
                $"Вы точно хотите удалить исполнителя договоров \"{performerName}\"?",
                "Удаление выбранного исполнителя договоров",
                NotificationButton.YesNo,
                NotificationIcon.Question) == NotificationResult.Yes)
            {
                IsLoading = true;

                try
                {
                    await _container.Services.PerformerService.DeleteAsync(SelectedPerformer.Id);

                    Performers.Remove(SelectedPerformer);
                }
                catch
                {
                    _container.Services.NotificationService.Show(
                        $"Не удалось удалить исполнителя договоров \"{performerName}\". Попробуйте повторить позже.",
                        "Ошибка при удалении выбранного исполнителя договоров",
                        icon: NotificationIcon.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private bool CanExecuteDeletePerformer(object obj) => SelectedPerformer != null;

        /// <summary>
        /// Формирует отображаемое имя исполнителя договора.
        /// </summary>
        /// <param name="performer">Исполнитель договора.</param>
        /// <returns>Фамилия, имя и отчество исполнителя договора.</returns>
        private static string GetPerformerName(Performer performer)
            => $"{performer.Surname} {performer.Name} {performer.Patronymic}".Trim();
    }
}
