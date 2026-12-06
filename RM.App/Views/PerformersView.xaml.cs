using RM.App.ViewModels;
using System.Windows.Controls;

namespace RM.App.Views
{
    /// <summary>
    /// Interaction logic for PerformersView.xaml
    /// </summary>
    public partial class PerformersView : UserControl
    {
        public PerformersView()
        {
            InitializeComponent();
        }

        private void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is PerformersViewModel viewModel)
            {
                viewModel.ReloadPerformersCommand.Execute(this);
            }
        }
    }
}
