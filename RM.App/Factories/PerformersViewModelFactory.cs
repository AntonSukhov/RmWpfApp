using RM.App.Dependencies.Performers;
using RM.App.ViewModels;
using System;

namespace RM.App.Factories
{
    /// <summary>
    /// Реализация фабрики модели представления <see cref="PerformersViewModel"/>.
    /// </summary>
    public class PerformersViewModelFactory : IPerformersViewModelFactory
    {
        private readonly Container _container;

        /// <summary>
        /// Инициализирует экземпляр <see cref="PerformersViewModelFactory"/>.
        /// </summary>
        /// <param name="container">Контейнер зависимостей исполнителей договоров.</param>
        public PerformersViewModelFactory(Container container)
        {
            _container = container
                ?? throw new ArgumentNullException(nameof(container));
        }

        /// <inheritdoc/>
        public PerformersViewModel Create() =>
            new PerformersViewModel(_container);
    }
}
