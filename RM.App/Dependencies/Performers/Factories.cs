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
        /// Получает фабрику модели представления <see cref="EditPerformerWindowViewModel"/>.
        /// </summary>
        /// <value>Фабрика модели представления окна <see cref="EditPerformerWindow"/>.</value>
        public IEditPerformerWindowViewModelFactory EditPerformerViewModelFactory { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Factories"/>.
        /// </summary>
        /// <param name="editPerformerWindowViewModelFactory">
        /// Фабрика модели представления <see cref="EditPerformerWindowViewModel"/>.
        /// </param>
        public Factories(IEditPerformerWindowViewModelFactory editPerformerWindowViewModelFactory)
        {
            EditPerformerViewModelFactory = editPerformerWindowViewModelFactory
                ?? throw new ArgumentNullException(nameof(editPerformerWindowViewModelFactory));
        }
    }
}
