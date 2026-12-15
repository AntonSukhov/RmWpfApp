using RM.App.ViewModels;

namespace RM.App.Factories
{
    /// <summary>
    /// Фабрика модели представления <see cref="CreatePerformerWindowViewModel"/>.
    /// </summary>
    public interface ICreatePerformerWindowViewModelFactory
    {
        /// <summary>
        /// Создает модель представления <see cref="CreatePerformerWindowViewModel"/>.
        /// </summary>
        /// <returns>Модель представления.</returns>
        CreatePerformerWindowViewModel Create();
    }
}