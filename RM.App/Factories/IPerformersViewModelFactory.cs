using RM.App.ViewModels;

namespace RM.App.Factories
{
    /// <summary>
    /// Фабрика модели представления <see cref="PerformersViewModel"/>.
    /// </summary>
    public interface IPerformersViewModelFactory
    {
        /// <summary>
        /// Создает модель представления <see cref="PerformersViewModel"/>.
        /// </summary>
        /// <returns>Модель представления.</returns>
        PerformersViewModel Create();
    }
}
