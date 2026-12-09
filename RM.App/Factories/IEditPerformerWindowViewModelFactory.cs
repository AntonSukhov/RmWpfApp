using RM.App.Enums;
using RM.App.ViewModels;

namespace RM.App.Factories
{
    /// <summary>
    /// Фабрика модели представления <see cref="EditPerformerWindowViewModel"/>.
    /// </summary>
    public interface IEditPerformerWindowViewModelFactory
    {
        /// <summary>
        /// Создает модель представления <see cref="EditPerformerWindowViewModel"/>.
        /// </summary>
        /// <param name="dialogMode">Режим открытия диалогово окна.</param>
        /// <returns>Модель представления.</returns>
        EditPerformerWindowViewModel Create(DialogMode dialogMode);
    }
}
