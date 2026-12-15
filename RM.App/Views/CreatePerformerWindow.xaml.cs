using RM.App.ViewModels;
using System.Windows;

namespace RM.App.Views
{
    /// <summary>
    /// Interaction logic for CreatePerformerWindow.xaml
    /// </summary>
    public partial class CreatePerformerWindow : Window
    {
        public CreatePerformerWindow()
        {
            InitializeComponent();

            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is CreatePerformerWindowViewModel oldViewModel)
            {
                oldViewModel.RequestClose -= OnRequestClose;
            }

            if (e.NewValue is CreatePerformerWindowViewModel newViewModel)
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