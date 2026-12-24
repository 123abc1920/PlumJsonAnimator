using System.IO;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.TransformModes;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.Factories;

public class ProjectFactory
{
    private readonly ProgramState _programState;
    private readonly AppSettingsState _appSettingsState;
    private readonly Interpolation _interpolation;
    private readonly EasingFactory _easingFactory;
    private readonly AttachmentFactory _attachmentFactory;
    private readonly MainEntitiesState _mainEntitiesState;
    private readonly AppSettings _appSettings;

    public ProjectFactory(
        ProgramState programState,
        Interpolation interpolation,
        AppSettingsState appSettingsState,
        EasingFactory easingFactory,
        AttachmentFactory attachmentFactory,
        MainEntitiesState mainEntitiesState,
        AppSettings appSettings
    )
    {
        _programState = programState;
        _interpolation = interpolation;
        _programState = programState;
        _easingFactory = easingFactory;
        _mainEntitiesState = mainEntitiesState;
        _attachmentFactory = attachmentFactory;
        _appSettingsState = appSettingsState;
        _appSettings = appSettings;
    }

    public Project GetProject(ProjectSettings projectSettings)
    {
        Project project = new Project(
            _programState,
            projectSettings,
            _interpolation,
            _easingFactory,
            _attachmentFactory,
            new NoMode(_mainEntitiesState, _programState)
        );

        return project;
    }

    public ProjectSettings GetProjectSettings()
    {
        var projectWorkspace = _appSettings._appSettings.Workspace;
        ProjectSettings projectSettings = new ProjectSettings(
            Path.Combine(projectWorkspace, _appSettingsState.SettingsFileName),
            _appSettings,
            _appSettingsState,
            _programState
        );

        return projectSettings;
    }

    public ProjectSettings GetProjectSettings(string path, string name)
    {
        ProjectSettings projectSettings = new ProjectSettings(
            path,
            name,
            _appSettings,
            _appSettingsState,
            _programState
        );

        return projectSettings;
    }
}
