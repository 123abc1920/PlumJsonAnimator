using Avalonia.Controls;
using Avalonia.Interactivity;
using PlumJsonAnimator.Common.Commands;
using PlumJsonAnimator.ViewModels;

// TODO: unique names in redactobjs
namespace PlumJsonAnimator.Views
{
    public partial class RenameDialog : UserControl
    {
        public RenameDialog()
        {
            InitializeComponent();
        }

        public RenameDialog(ViewModelBase viewModel)
            : this()
        {
            DataContext = viewModel;
        }

        private void SetName(object sender, RoutedEventArgs e)
        {
            if (DataContext is RenameViewModel viewModel)
            {
                string? newName = this.FindControl<TextBox>("name")?.Text;
                
                // TODO: RenameService?
                // var oldName = viewModel.renamableObject.GetName;
                // RenameCommand renameCommand = new RenameCommand(renamableObject, oldName, newName);
                // _historyManager.DoCommand(renameCommand);

                var parentWindow = this.VisualRoot as Window;
                parentWindow?.Close();
            }
        }
    }
}
