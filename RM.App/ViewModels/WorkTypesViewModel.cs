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
using System.Linq;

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
        /// Получает или задает выбранный вид работ.
        /// </summary>
        /// <value>Выбранный вид работ.</value>
        public WorkType SelectedWorkType
        {
            get => GetValue<WorkType>();
            set
            {
                SetValue(value);
                DeleteWorkTypeCommand?.RaiseCanExecuteChanged();
                EditWorkTypeCommand?.RaiseCanExecuteChanged();
            }
        }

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
        /// Получает команду редактирования вида работ.
        /// </summary>
        /// <value>Команда редактирования вида работ.</value>
        public RelayCommand EditWorkTypeCommand { get; }

        /// <summary>
        /// Получает команду удаления вида работ.
        /// </summary>
        /// <value>Команда удаления вида работ.</value>
        public RelayCommand DeleteWorkTypeCommand { get; }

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
            DeleteWorkTypeCommand = new RelayCommand(ExecuteDeleteWorkType,
                CanExecuteDeleteWorkType);
            EditWorkTypeCommand = new RelayCommand(ExecuteEditWorkType,
                CanExecuteEditWorkType);
        }

        private async void ExecuteReloadWorkTypes(object obj)
        {
            IsLoading = true;

            try
            {
                var pageOptions = new PageOptionsRequest { PageNumber = 1, PageSize = 1000 };
                var workTypeDtos = await _container.Services.WorkTypeService.GetAllAsync(pageOptions);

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
                    icon: NotificationIcon.Error);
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
                        WorkUnitId = viewModel.SelectedWorkUnit?.Id
                    };

                    var workTypeId = await _container.Services.WorkTypeService.CreateAsync(
                        workTypeCreationRequest);

                    WorkUnit workUnit = null;

                    if (workTypeCreationRequest.WorkUnitId != null)
                    {
                        var workUnitResponse = await _container.Services.WorkUnitService.GetByIdAsync(
                            workTypeCreationRequest.WorkUnitId.Value);

                        workUnit = _container.Mappers.WorkUnitMapper.Map(workUnitResponse);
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

        private async void ExecuteEditWorkType(object obj)
        {
            var viewModel = _container.Factories.EditWorkTypeWindowViewModelFactory.Create(DialogMode.Edit);
            viewModel.WorkTypeName = SelectedWorkType.Name;
            viewModel.InitialWorkUnitId = SelectedWorkType.WorkUnit?.Id;

            if (_container.Services.DialogService.Show(viewModel) == DialogResult.Confirmed)
            {
                IsLoading = true;

                try
                {
                    var workTypeUpdateRequest = new WorkTypeUpdationRequest
                    {
                        Id = SelectedWorkType.Id,
                        Name = viewModel.WorkTypeName,
                        WorkUnitId = viewModel.SelectedWorkUnit?.Id
                    };

                    await _container.Services.WorkTypeService.UpdateAsync(
                        workTypeUpdateRequest);

                    WorkUnit workUnit = null;

                    if (workTypeUpdateRequest.WorkUnitId != null)
                    {
                        var workUnitResponse = await _container.Services.WorkUnitService.GetByIdAsync(
                            workTypeUpdateRequest.WorkUnitId.Value);

                        workUnit = _container.Mappers.WorkUnitMapper.Map(workUnitResponse);
                    }

                    var workType = new WorkType
                    {
                        Id = workTypeUpdateRequest.Id,
                        Name = workTypeUpdateRequest.Name,
                        WorkUnit = workUnit
                    };

                    var workTypeUpdated = WorkTypes.FirstOrDefault(wt => wt.Id == workTypeUpdateRequest.Id);

                    if (workTypeUpdated != null)
                    {
                        workTypeUpdated.Name = workType.Name;
                        workTypeUpdated.WorkUnit = workType.WorkUnit;
                    }
                }
                catch
                {
                    _container.Services.NotificationService.Show(
                        "Не удалось отредактировать вид работ. Попробуйте повторить позже.",
                        "Ошибка при редактировании вида работ",
                        icon: NotificationIcon.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }

        }

        private bool CanExecuteEditWorkType(object obj) => SelectedWorkType != null;
        private async void ExecuteDeleteWorkType(object obj)
        {
            if (_container.Services.NotificationService.Show(
                $"Вы точно хотите удалить вид работ \"{SelectedWorkType.Name}\"?",
                "Удаление выбранного вида работ",
                NotificationButton.YesNo,
                NotificationIcon.Question) == NotificationResult.Yes)
            {
                IsLoading = true;

                try
                {
                    await _container.Services.WorkTypeService.DeleteAsync(SelectedWorkType.Id);

                    WorkTypes.Remove(SelectedWorkType);
                }
                catch
                {
                    _container.Services.NotificationService.Show(
                        $"Не удалось удалить вид работ \"{SelectedWorkType.Name}\". Попробуйте повторить позже.",
                        "Ошибка при удалении выбранного вида работ",
                        icon: NotificationIcon.Error);
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private bool CanExecuteDeleteWorkType(object obj) => SelectedWorkType != null;
    }
}
