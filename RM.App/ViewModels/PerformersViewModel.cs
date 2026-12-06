using Infrastructure.Foundation.Commands;
using Infrastructure.Mvvm.ViewModels;
using Infrastructure.Wpf.Enums;
using RM.Api.DTOs.Requests;
using RM.App.Dependencies.Performers;
using RM.App.Models;
using RM.App.Views;
using System;
using System.Collections.ObjectModel;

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
        /// Получает команду перезагрузки списка исполнителей договоров из сервиса.
        /// </summary>
        /// <value>Команда перезагрузки списка исполнителей договоров.</value>
        public RelayCommand ReloadPerformersCommand { get; }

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
        }

        private async void ExecuteReloadPerformers(object obj)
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
    }
}
