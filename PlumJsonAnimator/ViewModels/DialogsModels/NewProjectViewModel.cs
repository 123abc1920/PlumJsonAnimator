using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.ViewModels;

// TODO: rename dialogs localization
public partial class NewProjectViewModel : ViewModelBase
{
    public NewProjectViewModel(
        ProgramState programState,
        MainEntitiesState mainEntitiesState,
        AppSettingsState appSettingsState,
        Dialogs dialogs,
        AppSettings appSettings,
        LocalizationService localizationService,
        ImageExporter imageExporter,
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
        ) { }

    public bool NewProject(string? projectName, string? projectPath)
    {
        return PlumApp.NewProject(projectName, projectPath);
    }
}
