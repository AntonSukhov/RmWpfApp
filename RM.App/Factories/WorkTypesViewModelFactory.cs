using RM.App.Dependencies.WorkTypes;
using RM.App.ViewModels;
using System;

namespace RM.App.Factories
{
    /// <summary>
    /// Реализация фабрики модели представления <see cref="WorkTypesViewModel"/>.
    /// </summary>
    public class WorkTypesViewModelFactory : IWorkTypesViewModelFactory
    {
        private readonly Container _container;

        /// <summary>
        /// Инициализирует экземпляр <see cref="WorkTypesViewModelFactory"/>.
        /// </summary>
        /// <param name="container">Контейнер зависимостей видов работ.</param>
        public WorkTypesViewModelFactory(Container container)
        {
            _container = container
                ?? throw new ArgumentNullException(nameof(container));
        }

        /// <inheritdoc/>
        public WorkTypesViewModel Create() =>
            new WorkTypesViewModel(_container);
    }
}
