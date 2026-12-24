using System;
using System.Windows.Input;
using Avalonia.Controls;
using PlumJsonAnimator.Common.Commands;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.CustomUIElements;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.Attachments;
using PlumJsonAnimator.Models.Resources;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Models.TransformModes;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.ViewModels;

// TODO: docs
public partial class MainWindowViewModel : ViewModelBase
{
    public Control? Canvas
    {
        get { return _imageExporter.Canvas; }
        set { _imageExporter.Canvas = value; }
    }

    public int CanvasWidth
    {
        get { return ProgramState.CanvasWidth; }
        set
        {
            if (ProgramState.CanvasWidth != value)
            {
                ProgramState.CanvasWidth = value;
                OnPropertyChanged(nameof(CanvasWidth));
            }
        }
    }

    public int CanvasHeight
    {
        get { return ProgramState.CanvasHeight; }
        set
        {
            if (ProgramState.CanvasHeight != value)
            {
                ProgramState.CanvasHeight = value;
                OnPropertyChanged(nameof(CanvasHeight));
            }
        }
    }

    public int CurrentTab
    {
        get => ProgramState.CurrentTab;
        set
        {
            if (ProgramState.CurrentTab != value)
            {
                ProgramState.CurrentTab = value;
                CurrentBone = null;
                OnPropertyChanged(nameof(CurrentTab));
            }
        }
    }

    public TimelineControl? Timeline;
    public double CurrentTime
    {
        get { return CurrentProject.CurrentAnimation.CurrentTime; }
        set
        {
            if (CurrentProject.CurrentAnimation.CurrentTime != value)
            {
                CurrentProject.CurrentAnimation.CurrentTime = value;
                CurrentProject.CurrentAnimation.SetupBones();
                foreach (Slot s in CurrentProject.Slots)
                {
                    s.UpdateDrawOrderOffset(CurrentProject.CurrentAnimation);
                }
                OnPropertyChanged(nameof(CurrentTime));
            }
        }
    }

    public JsonError? JsonErrorObj
    {
        get { return MainEntitiesState?.JsonError; }
    }

    public int FPS
    {
        get { return AppSettingsState.FPS; }
    }

    public bool DrawBones
    {
        get { return ProgramState.DrawBones; }
        set
        {
            if (ProgramState.DrawBones != value)
            {
                ProgramState.DrawBones = value;
                OnPropertyChanged(nameof(DrawBones));
            }
        }
    }

    public bool SetBasePos
    {
        get { return ProgramState.SetBasePos; }
        set
        {
            if (ProgramState.SetBasePos != value)
            {
                ProgramState.SetBasePos = value;
                OnPropertyChanged(nameof(SetBasePos));
            }
        }
    }

    public bool CaptureMode
    {
        get { return ProgramState.CaptureMode; }
        set
        {
            if (ProgramState.CaptureMode != value)
            {
                ProgramState.CaptureMode = value;
                OnPropertyChanged(nameof(CaptureMode));
            }
        }
    }

    private string _transformMode = "";
    public string TransformMode
    {
        get => _transformMode;
        set
        {
            // TODO: factory!!!
            if (_transformMode != value)
            {
                _transformMode = value;

                if (value == "transform")
                {
                    CurrentProject!.CurrentMode = new TransformMode(
                        MainEntitiesState,
                        ProgramState
                    );
                }
                else if (value == "rotate")
                {
                    CurrentProject!.CurrentMode = new RotateMode(MainEntitiesState, ProgramState);
                }
                else if (value == "scale")
                {
                    CurrentProject!.CurrentMode = new ScaleMode(MainEntitiesState, ProgramState);
                }
                else if (value == "shear")
                {
                    CurrentProject!.CurrentMode = new ShearMode(MainEntitiesState, ProgramState);
                }
                else
                {
                    CurrentProject!.CurrentMode = new NoMode(MainEntitiesState, ProgramState);
                }

                OnPropertyChanged(nameof(TransformMode));
                OnPropertyChanged(nameof(IsTransformModeActive));
            }
        }
    }

    private EasingTypes _easingMode = EasingTypes.LINEAR;
    public EasingTypes EasingMode
    {
        get => _easingMode;
        set
        {
            if (_easingMode != value)
            {
                _easingMode = value;
                OnPropertyChanged();
            }
        }
    }

    public DateTime LastSaveTime
    {
        get => ProgramState.LastSaveTime;
        set => ProgramState.LastSaveTime = value;
    }

    public string IsTransformModeActive => TransformMode;

    public Bone? CurrentBone
    {
        get => MainEntitiesState.SelectedItem as Bone;
        set
        {
            if (value is null)
            {
                MainEntitiesState.SelectedItem = null;
                OnPropertyChanged(nameof(CurrentBone));
                return;
            }

            if (value is Bone bone && MainEntitiesState.SelectedItem != bone)
            {
                MainEntitiesState.SelectedItem = (IPresentableItem?)bone;
                bone.UpdateSlots(CurrentProject.CurrentSkin);
                OnPropertyChanged(nameof(CurrentBone));
            }
        }
    }

    private const double ZoomStep = 0.1;
    private const double MinZoomCanvas = 0.1;
    private const double MaxZoomCanvas = 5.0;
    public double ZoomCanvas
    {
        get => ProgramState.ZoomCanvas;
        set
        {
            if (ProgramState.ZoomCanvas != value && value > MinZoomCanvas && value < MaxZoomCanvas)
            {
                ProgramState.ZoomCanvas = value;
                CanvasWidth = (int)(Consts.BaseCanvasSize * value);
                CanvasHeight = (int)(Consts.BaseCanvasSize * value);
                OnPropertyChanged(nameof(ZoomCanvas));
            }
        }
    }

    public bool CanGenerateProject()
    {
        return _canvasRenderer.CanGenerateProject();
    }

    public void RegenerateProject()
    {
        _jsonCode.Regenerate(CurrentProject, true);
    }

    public void SetMainWin(Window window)
    {
        _dialogs.MainWin = window;
    }

    public async void ShowDialog(string title, Window owner, DialogType viewType)
    {
        ViewModelBase viewModel = _viewModelFactory.GetViewModel(viewType);
        _dialogs.ShowDialog(title, viewModel, owner, viewType);
    }

    public ExportResult ExportSpineJson(string outFolder)
    {
        return _jsonExport.exportSpineJson(outFolder, CurrentProject);
    }

    public ExportResult ImportSpineJson(string inputFile)
    {
        return _jsonExport.importSpineJson(inputFile, CurrentProject);
    }

    public void AddRes(string[] paths)
    {
        _projectFilesManager.GetProjectDir(CurrentProject);

        foreach (string p in paths)
        {
            string resName = "img" + CurrentProject?.Resources.Count.ToString();
            string ext = _projectFilesManager.CopyRes(resName, p, CurrentProject);
            if (ext != "")
            {
                Res image = new ImageRes(
                    _projectFilesManager,
                    _projectFilesManager.GetResDir(CurrentProject, $"{resName}{ext}"),
                    resName,
                    ext
                );
                CurrentProject?.AddRes(image);
            }
        }
    }

    public void DropSlotToBone(int id, Res res)
    {
        Bone bone = CurrentProject.MainSkeleton.GetBoneById(id);
        if (bone != null)
        {
            DropImageToBoneCommand dropImageToBoneCommand = new DropImageToBoneCommand(
                bone,
                CurrentProject,
                res,
                new Slot(
                    CurrentProject.CurrentAnimation,
                    $"slot{Counter.GenerateNamePostfix()}",
                    bone
                ),
                _attachmentFactory,
                new AttachmentDTO() { Name = res.Name, Res = res }
            );
            _historyManager.DoCommand(dropImageToBoneCommand);
        }
    }

    public async void OpenProject(Window win)
    {
        var path = await _projectFilesManager.OpenProjectDialog(win);

        if (path == "" || path == null)
            return;

        ProjectSettings projectSettings = _projectFactory.GetProjectSettings();
        _appSettings.ChangeProject(projectSettings.GetSettingsData());
        Project newProject = _projectFactory.GetProject(projectSettings);

        _projectFilesManager.InitProject(newProject);
    }

    public string Prettify(string text)
    {
        if (text == null)
        {
            return "";
        }
        return _prettify.prettify(text);
    }

    public void Transform(double a, double b)
    {
        if (_mainEntitiesState.SelectedItem is Bone bone)
        {
            CurrentProject?.CurrentMode.Transform(
                bone,
                a,
                b,
                _easingFactory.CreateEasing(_programState.CurrentEasingType)
            );
        }
    }

    public ICommand AddBoneView { get; }
    public ICommand RenameRes { get; }
    public ICommand DeleteRes { get; }
    public ICommand RenameBone { get; }
    public ICommand DeleteBone { get; }
    public ICommand AddAnimation { get; }
    public ICommand AddSkin { get; }
    public ICommand DeleteAnimation { get; }
    public ICommand DeleteSkin { get; }
    public ICommand SaveProject { get; }
    public ICommand PrevKeyFrame { get; }
    public ICommand NextKeyFrame { get; }
    public ICommand AddKeyFrame { get; }
    public ICommand DeleteKeyFrame { get; }
    public ICommand PlayAnim { get; }
    public ICommand ZoomCanvasComm { get; }
    public ICommand ToggleTransformModeCommand { get; }
    public ICommand SetEasingModeCommand { get; }
    public ICommand Undo { get; }
    public ICommand Redo { get; }

    public readonly AttachmentFactory _attachmentFactory;
    private readonly ProjectFactory _projectFactory;
    private readonly CanvasRenderer _canvasRenderer;
    private readonly JsonCode _jsonCode;
    private readonly JsonExport _jsonExport;
    private readonly Prettify _prettify;
    private readonly Engine _engine;
    private readonly HistoryManager _historyManager;
    private readonly MainEntitiesState _mainEntitiesState;
    private readonly ProgramState _programState;
    private readonly EasingFactory _easingFactory;

    public PanelState PanelState { get; set; }

    public MainWindowViewModel(
        AppSettings appSettings,
        ProgramState programState,
        AppSettingsState appSettingsState,
        MainEntitiesState mainEntitiesState,
        ImageExporter imageExporter,
        LocalizationService localizationService,
        Dialogs dialogs,
        PlumApp plumApp,
        AttachmentFactory attachmentFactory,
        PanelState panelState,
        ViewModelFactory viewModelFactory,
        ProjectFactory projectFactory,
        ProjectFilesManager projectFilesManager,
        CanvasRenderer canvasRenderer,
        JsonCode jsonCode,
        JsonExport jsonExport,
        Prettify prettify,
        Engine engine,
        HistoryManager historyManager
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
        _attachmentFactory = attachmentFactory;
        _projectFactory = projectFactory;
        _projectFilesManager = projectFilesManager;
        _canvasRenderer = canvasRenderer;
        _jsonCode = jsonCode;
        _jsonExport = jsonExport;
        _prettify = prettify;
        _engine = engine;
        _historyManager = historyManager;

        PanelState = panelState;

        programState.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(ProgramState.LastSaveTime))
                base.OnPropertyChanged(nameof(LastSaveTime));
        };

        var appSettingsVM =
            _viewModelFactory.GetViewModel(DialogType.SETTINGS) as AppSettingsViewModel;
        if (appSettingsVM is not null)
        {
            appSettingsVM.CurrentTheme = appSettingsVM.Themes[0];
        }

        ProgramState.TimeUpdated += () =>
        {
            if (CurrentProject is null)
                return;

            foreach (Slot s in CurrentProject.Slots)
            {
                s.UpdateDrawOrderOffset(CurrentProject.CurrentAnimation);
            }
            OnPropertyChanged(nameof(CurrentTime));
        };

        ToggleTransformModeCommand = new Command(parameter =>
        {
            if (parameter is string mode)
            {
                if (TransformMode == mode)
                {
                    TransformMode = "";
                }
                else
                {
                    TransformMode = mode;
                }
            }
        });

        AddBoneView = new Command(parameter =>
        {
            if (parameter is TreeView treeView)
            {
                Bone? selectedItem = treeView.SelectedItem as Bone;
                AddBoneCommand command = new AddBoneCommand(selectedItem, CurrentProject);
                _historyManager.DoCommand(command);
            }
        });
        RenameRes = new Command(parameter =>
        {
            if (parameter is ListBox resList)
            {
                Res? selectedRes = resList.SelectedItem as Res;
                OpenRenameDialog(selectedRes);
            }
        });
        DeleteRes = new Command(parameter =>
        {
            if (parameter is ListBox resList)
            {
                Res? res = resList.SelectedItem as Res;
                if (res != null)
                {
                    foreach (Skin s in CurrentProject.Skins)
                    {
                        s.RemoveResIfContains(res);
                    }
                    CurrentProject.Resources.Remove(res);
                    _projectFilesManager.DeleteResource(res.Name, res.Ext, CurrentProject);
                }
            }
        });
        RenameBone = new Command(parameter =>
        {
            if (parameter is TreeView boneTreeView)
            {
                Bone? bone = boneTreeView.SelectedItem as Bone;
                OpenRenameDialog(bone);
            }
        });
        DeleteBone = new Command(_ =>
        {
            DeleteBoneCommand command = new DeleteBoneCommand(CurrentBone, CurrentProject);
            _historyManager.DoCommand(command);
        });
        AddAnimation = new Command(_ =>
        {
            AddAnimationCommand addAnimationCommand = new AddAnimationCommand(CurrentProject);
            _historyManager.DoCommand(addAnimationCommand);
        });
        AddSkin = new Command(_ =>
        {
            AddSkinCommand addSkinCommand = new AddSkinCommand(CurrentProject);
            _historyManager.DoCommand(addSkinCommand);
        });
        DeleteAnimation = new Command(_ =>
        {
            DeleteAnimationCommand deleteAnimationCommand = new DeleteAnimationCommand(
                CurrentProject,
                CurrentProject.CurrentAnimation
            );
            _historyManager.DoCommand(deleteAnimationCommand);
        });
        DeleteSkin = new Command(_ =>
        {
            DeleteSkinCommand deleteSkinCommand = new DeleteSkinCommand(
                CurrentProject,
                CurrentProject.CurrentSkin
            );
            _historyManager.DoCommand(deleteSkinCommand);
        });

        SaveProject = new Command(_ =>
        {
            bool? isSuccess = CurrentProject?.SaveProject(_jsonCode);
            if (isSuccess is not null && isSuccess == true)
            {
                Popups.ShowPopup(
                    GetMessage(LocalizationConsts.SAVED),
                    GetMessage(LocalizationConsts.INFO_MESSAGE)
                );
            }
        });

        PrevKeyFrame = new Command(_ =>
        {
            if (CurrentBone != null && CurrentProject?.CurrentAnimation is not null)
            {
                CurrentTime = CurrentProject.CurrentAnimation.FindKeyFrame(
                    CurrentBone,
                    CurrentProject.CurrentAnimation.CurrentTime,
                    CurrentProject.CurrentMode.Type,
                    false
                );
            }
        });
        NextKeyFrame = new Command(_ =>
        {
            if (CurrentBone != null && CurrentProject?.CurrentAnimation is not null)
            {
                CurrentTime = CurrentProject.CurrentAnimation.FindKeyFrame(
                    CurrentBone,
                    CurrentProject.CurrentAnimation.CurrentTime,
                    CurrentProject.CurrentMode.Type,
                    true
                );
            }
        });
        AddKeyFrame = new Command(_ =>
        {
            if (_mainEntitiesState.SelectedItem is Bone bone)
            {
                AddKeyFrameCommand addKeyFrameCommand = new AddKeyFrameCommand(
                    CurrentProject.CurrentAnimation,
                    bone,
                    CurrentProject.CurrentMode.Type,
                    _easingFactory.CreateEasing(_programState.CurrentEasingType)
                );
                _historyManager.DoCommand(addKeyFrameCommand);
            }
        });
        DeleteKeyFrame = new Command(_ =>
        {
            if (_mainEntitiesState.SelectedItem is Bone bone)
            {
                DeleteKeyFrameCommand deleteKeyFrameCommand = new DeleteKeyFrameCommand(
                    CurrentProject.CurrentAnimation,
                    bone,
                    CurrentProject.CurrentMode.Type
                );
                _historyManager.DoCommand(deleteKeyFrameCommand);
            }
        });

        PlayAnim = new Command(_ =>
        {
            _engine.runAnimation(CurrentProject?.CurrentAnimation);
        });

        ZoomCanvasComm = new Command(parameter =>
        {
            if (parameter is string isZoomPlus)
            {
                if (isZoomPlus == "true")
                {
                    ZoomCanvas += ZoomStep;
                }
                else
                {
                    ZoomCanvas -= ZoomStep;
                }
            }
        });
        SetEasingModeCommand = new Command(_ =>
        {
            CurrentProject?.CurrentAnimation?.ChangeCurrentEasingMode(
                CurrentBone,
                _easingMode,
                CurrentProject.CurrentMode.Type
            );
        });

        Undo = new Command(_ =>
        {
            _historyManager.Undo();
        });
        Redo = new Command(_ =>
        {
            _historyManager.Redo();
        });
    }
}
