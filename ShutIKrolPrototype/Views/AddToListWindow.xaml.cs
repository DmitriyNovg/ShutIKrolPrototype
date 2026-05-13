using System.Windows;

namespace ShutIKrolPrototype.Views
{
    public partial class AddToListWindow : Window
    {
        public int SelectedStatusId { get; private set; } = 3;

        public AddToListWindow()
        {
            InitializeComponent();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (RbAbandoned.IsChecked == true) SelectedStatusId = 1;
            else if (RbPlanned.IsChecked == true) SelectedStatusId = 2;
            else if (RbReading.IsChecked == true) SelectedStatusId = 3;
            else if (RbRead.IsChecked == true) SelectedStatusId = 4;
            DialogResult = true;
            Close();
        }
    }
}