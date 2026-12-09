using RM.App.Enums;
using RM.App.ViewModels;

namespace RM.App.Factories
{
    /// <summary>
    /// Реализация фабрики модели представления <see cref="EditPerformerWindowViewModel"/>.
    /// </summary>
    public class EditPerformerWindowViewModelFactory : IEditPerformerWindowViewModelFactory
    {
        /// <inheritdoc/>
        public EditPerformerWindowViewModel Create(DialogMode dialogMode)
        {
            return new EditPerformerWindowViewModel(dialogMode);
        }
    }
}
