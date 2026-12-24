using System.IO;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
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
        PlumApp plumApp,
        ProjectFactory projectFactory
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
        _projectFactory = projectFactory;
    }

    private readonly ProjectFactory _projectFactory;

    public bool NewProject(string? projectName, string? projectPath)
    {
        if (projectName != null && projectPath != null)
        {
            CurrentProject?.SaveProjectSettings();

            ProjectSettings projectSettings = _projectFactory.GetProjectSettings(
                projectPath,
                projectName
            );

            _appSettings.ChangeProject(projectSettings.GetSettingsData());

            Project newProject = _projectFactory.GetProject(projectSettings);

            CurrentProject = newProject;

            _projectFilesManager.CreateProjectDir(newProject);

            return true;
        }
        return false;
    }
}
