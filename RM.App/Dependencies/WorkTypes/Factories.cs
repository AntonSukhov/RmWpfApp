using RM.App.Factories;
using RM.App.ViewModels;
using RM.App.Views;
using System;

namespace RM.App.Dependencies.WorkTypes
{
    /// <summary>
    /// Фабрики, используемые моделью представления <see cref="WorkTypesViewModel"/>.
    /// </summary>
    public class Factories
    {
        /// <summary>
        /// Получает фабрику модели представления <see cref="EditWorkTypeWindowViewModel"/>.
        /// </summary>
        /// <value>Фабрика модели представления окна <see cref=" EditWorkTypeWindow"/>.</value>
        public IEditWorkTypeWindowViewModelFactory EditWorkTypeWindowViewModelFactory { get; }

        /// <summary>
        /// Инициализирует экземпляр <see cref="Factories"/>.
        /// </summary>
        /// <param name="editWorkTypeWindowViewModelFactory">
        /// Фабрика модели представления <see cref="ViewModels.EditWorkTypeWindowViewModel"/>.
        /// </param>
        public Factories(IEditWorkTypeWindowViewModelFactory editWorkTypeWindowViewModelFactory)
        {
            EditWorkTypeWindowViewModelFactory = editWorkTypeWindowViewModelFactory
                ?? throw new ArgumentNullException(nameof(editWorkTypeWindowViewModelFactory));
        }
    }
}
