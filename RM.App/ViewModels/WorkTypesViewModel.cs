using Infrastructure.Foundation.Commands;
using Infrastructure.Mvvm.ViewModels;
using Infrastructure.Wpf.Enums;
using RM.Api.DTOs.Requests;
using RM.App.Dependencies.WorkTypes;
using RM.App.Enums;
using RM.App.Models;
using RM.App.Views;
using System;
using System.Collections.ObjectModel;

namespace RM.App.ViewModels
{
    /// <summary>
    /// Модель представления для представления <see cref="WorkTypesView"/>.
    /// </summary>
    public class WorkTypesViewModel : LoadingViewModelBase
    {
        private readonly Container _container;

        /// <summary>
        /// Получает виды работ.
        /// </summary>
        /// <value>Виды работ.</value>
        public ObservableCollection<WorkType> WorkTypes { get; }

        /// <summary>
        /// Получает команду перезагрузки списка видов работ из сервиса.
        /// </summary>
        /// <value>Команда перезагрузки списка видов работ.</value>
        public RelayCommand ReloadWorkTypesCommand { get; }

        /// <summary>
        /// Получает команду создания вида работ.
        /// </summary>
        /// <value>Команда создания вида работ.</value>
        public RelayCommand CreateWorkTypeCommand { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="WorkTypesViewModel"/>.
        /// </summary>
        /// <param name="container">Контейнер зависимостей видов работ.</param>
        public WorkTypesViewModel(Container container)
        {
            _container = container
                ?? throw new ArgumentNullException(nameof(container));

            WorkTypes = new ObservableCollection<WorkType>();

            ReloadWorkTypesCommand = new RelayCommand(ExecuteReloadWorkTypes);
            CreateWorkTypeCommand = new RelayCommand(ExecuteCreateWorkType);
        }

        private async void ExecuteReloadWorkTypes(object obj)
        {
            IsLoading = true;

            try
            {
                var workTypeDtos = await _container.Services.WorkTypeService.GetAllAsync(
                    new Api.DTOs.Requests.PageOptionsRequest
                    {
                        PageNumber = 1,
                        PageSize = 1000
                    });

                WorkTypes.Clear();

                foreach (var item in workTypeDtos)
                {
                    var workType = _container.Mappers.WorkTypeMapper.Map(item);

                    WorkTypes.Add(workType);
                }
            }
            catch
            {
                _container.Services.NotificationService.Show(
                    "Не удалось загрузить виды работ. Попробуйте повторить позже.",
                    "Ошибка при загрузке видов работ",
                    icon: Infrastructure.Wpf.Enums.NotificationIcon.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void ExecuteCreateWorkType(object obj)
        {
            var viewModel = _container.Factories.EditWorkTypeWindowViewModelFactory.Create(DialogMode.Create);

            if (_container.Services.DialogService.Show(viewModel) == DialogResult.Confirmed)
            {
                IsLoading = true;

                try
                {
                    var workTypeCreationRequest = new WorkTypeCreationRequest
                    {
                        Name = viewModel.WorkTypeName,
                        WorkUnitId = viewModel.ResultWorkUnit?.Id
                    };


                    var workTypeId = await _container.Services.WorkTypeService.CreateAsync(
                        workTypeCreationRequest);

                    WorkUnit workUnit = null;

                    if (workTypeCreationRequest.WorkUnitId != null)
                    {

                        var workUnitResponse = await _container.Services.WorkUnitService.GetByIdAsync(workTypeCreationRequest.WorkUnitId.Value);
                        workUnit = new WorkUnit
                        {
                            Id = workUnitResponse.Id,
                            Name = workUnitResponse.Name,
                        };
                    }

                    var workType = new WorkType
                    {
                        Id = workTypeId,
                        Name = workTypeCreationRequest.Name,
                        WorkUnit = workUnit
                    };

                    WorkTypes.Add(workType);

                }
                catch
                {
                    _container.Services.NotificationService.Show(
                        "Не удалось создать вид работ. Попробуйте повторить позже.",
                        "Ошибка при создании вида работ",
                        icon: NotificationIcon.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }
    }
}
