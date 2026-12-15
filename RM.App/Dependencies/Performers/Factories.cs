using RM.App.Factories;
using RM.App.ViewModels;
using RM.App.Views;
using System;

namespace RM.App.Dependencies.Performers
{
    /// <summary>
    /// Фабрики, используемые моделью представления <see cref="PerformersViewModel"/>.
    /// </summary>
    public class Factories
    {
        /// <summary>
        /// Получает фабрику модели представления <see cref="CreatePerformerWindowViewModel"/>.
        /// </summary>
        /// <value>Фабрика модели представления окна <see cref="CreatePerformerWindow"/>.</value>
        public ICreatePerformerWindowViewModelFactory CreatePerformerWindowViewModelFactory { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Factories"/>.
        /// </summary>
        /// <param name="createPerformerWindowViewModelFactory">
        /// Фабрика модели представления <see cref="CreatePerformerWindowViewModel"/>.
        /// </param>
        public Factories(ICreatePerformerWindowViewModelFactory createPerformerWindowViewModelFactory)
        {
            CreatePerformerWindowViewModelFactory = createPerformerWindowViewModelFactory
                ?? throw new ArgumentNullException(nameof(createPerformerWindowViewModelFactory));
        }
    }
}
