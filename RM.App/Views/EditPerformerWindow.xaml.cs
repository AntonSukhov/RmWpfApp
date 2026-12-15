using RM.App.ViewModels;
using System.Windows;

namespace RM.App.Views
{
    /// <summary>
    /// Interaction logic for EditPerformerWindow.xaml
    /// </summary>
    public partial class EditPerformerWindow : Window
    {
        public EditPerformerWindow()
        {
            InitializeComponent();

            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is EditPerformerWindowViewModel oldViewModel)
            {
                oldViewModel.RequestClose -= OnRequestClose;
            }

            if (e.NewValue is EditPerformerWindowViewModel newViewModel)
            {
                newViewModel.RequestClose += OnRequestClose;
            }
        }

        private void OnRequestClose(object sender, System.EventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
