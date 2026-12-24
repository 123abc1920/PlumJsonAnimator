using System;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;

namespace PlumJsonAnimator.Services;

public class PlumApp
{
    public LocalizationService Localization { get; }

    private readonly AppSettings _appSettings;
    private readonly AutoSaver _autoSaver;
    private readonly ProjectFilesManager _projectFilesManager;
    private readonly ProgramState _programState;
    private readonly MainEntitiesState _mainEntitiesState;
    private readonly ProjectFactory _projectFactory;

    public PlumApp(
        AppSettings appSettings,
        LocalizationService localization,
        AutoSaver autoSaver,
        ProjectFilesManager projectFilesManager,
        ProgramState programState,
        MainEntitiesState mainEntitiesState,
        ProjectFactory projectFactory
    )
    {
        Localization = localization;

        _appSettings = appSettings;
        _autoSaver = autoSaver;
        _projectFilesManager = projectFilesManager;
        _programState = programState;
        _mainEntitiesState = mainEntitiesState;
        _projectFactory = projectFactory;
    }

    public void Start()
    {
        Localization.LoadLangs();
        Localization.LoadLangResorce();

        _appSettings.ReadSettings();

        _mainEntitiesState.CaptureArea = _appSettings.CreateCaptureArea(
            _programState.CanvasWidth,
            _programState.CanvasHeight
        );

        _programState.LastSaveTime = DateTime.Now;

        ProjectSettings projectSettings = _projectFactory.GetProjectSettings();
        _projectFilesManager.InitProject(_projectFactory.GetProject(projectSettings));

        _ = _autoSaver.StartAutoSaveAsync(_programState.AutoSaveSec);
    }

    // public void AddSlot()
    // {
    //     if (_globalState.SelectedItem is Bone bone)
    //     {
    //         Slot s = new Slot(_globalState, bone);
    //         AddSlotCommand addSlotCommand = new AddSlotCommand(
    //             _globalState.CurrentProject,
    //             s,
    //             bone
    //         );
    //         _historyManager.DoCommand(addSlotCommand);
    //     }
    // }

    // public void DeleteSlot(Slot? selectedSlot)
    // {
    //     if (_globalState.SelectedItem is Bone bone)
    //     {
    //         if (selectedSlot != null)
    //         {
    //             DeleteSlotCommand deleteSlotCommand = new DeleteSlotCommand(
    //                 _globalState.CurrentProject,
    //                 selectedSlot,
    //                 bone
    //             );
    //             _historyManager.DoCommand(deleteSlotCommand);
    //         }
    //     }
    // }
}
