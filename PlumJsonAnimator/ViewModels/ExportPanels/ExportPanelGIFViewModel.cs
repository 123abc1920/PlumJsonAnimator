using System.Threading.Tasks;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Services;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Enums;

namespace PlumJsonAnimator.ViewModels;

public partial class ExportPanelGIFViewModel : ViewModelBase
{
    private double _progressValue = 0;
    public double ProgressValue
    {
        get => _progressValue;
        set
        {
            if (value != _progressValue)
            {
                _progressValue = value;
                OnPropertyChanged(nameof(ProgressValue));
            }
        }
    }

    public string ExportPath
    {
        get { return _imageExporter.ExportPath; }
        set
        {
            if (_imageExporter.ExportPath != value)
            {
                _imageExporter.ExportPath = value;
                OnPropertyChanged(nameof(ExportPath));
            }
        }
    }

    public ExportPanelGIFViewModel(
        GlobalState globalState,
        Dialogs dialogs,
        ImageExporter imageExporter,
        AppSettings appSettings,
        LocalizationService localizationService,
        ViewModelFactory viewModelFactory,
        PlumApp plumApp
    )
        : base(
            globalState,
            dialogs,
            appSettings,
            localizationService,
            imageExporter,
            viewModelFactory,
            plumApp
        )
    {
        _imageExporter.ProgressChanged += (sender, percent) =>
        {
            ProgressValue = percent;
        };
    }

    public async Task<ExportResult> ExportAsGif(double start, double end, string outputFolder)
    {
        return await PlumApp.ExportAsGif(start, end, outputFolder);
    }
}
