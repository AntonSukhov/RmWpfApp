using RM.App.Factories;
using System;

namespace RM.App.Dependencies.WorkTypes
{
    /// <summary>
    /// Фабрики, используемые моделью представления видов работ.
    /// </summary>
    public class Factories
    {
        /// <summary>
        /// Получает фабрику модели представления <see cref="ViewModels.EditWorkTypeWindowViewModel"/>.
        /// </summary>
        /// <value>Фабрика модели представления окна создания/редактирования вида работ.</value>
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
