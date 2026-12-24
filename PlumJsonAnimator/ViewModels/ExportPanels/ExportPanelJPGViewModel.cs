using System.Threading.Tasks;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.ViewModels;

public partial class ExportPanelJPGViewModel : ViewModelBase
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

    public ExportPanelJPGViewModel(
        ProgramState programState,
        MainEntitiesState mainEntitiesState,
        AppSettingsState appSettingsState,
        Dialogs dialogs,
        ImageExporter imageExporter,
        AppSettings appSettings,
        LocalizationService localizationService,
        ViewModelFactory viewModelFactory,
        PlumApp plumApp
    )
        : base(
            programState,
            mainEntitiesState,
            appSettingsState,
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

    public async Task<ExportResult> ExportAsJpg(double start, double end, string outputFolder)
    {
        ExportResult result = await _imageExporter.ExportAsJpg(
            start,
            end,
            outputFolder,
            CurrentProject
        );
        return result;
    }
}
