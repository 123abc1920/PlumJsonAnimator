using System;
using System.Windows.Input;
using Avalonia.Controls;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Constants.Command;
using PlumJsonAnimator.Common.CustomUIElements;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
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
        return PlumApp.CanGenerateProject();
    }

    public void RegenerateProject()
    {
        PlumApp.RegenerateProject();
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

    public ExportResult exportSpineJson(string outFolder)
    {
        return PlumApp.ExportSpineJson(outFolder);
    }

    public ExportResult importSpineJson(string inputFile)
    {
        return PlumApp.ImportSpineJson(inputFile);
    }

    public void AddRes(string[] paths)
    {
        PlumApp.AddRes(paths);
    }

    public void DropSlotToBone(int id, Res res)
    {
        PlumApp.DropImageToBone(id, res);
    }

    public async void OpenProject(Window win)
    {
        PlumApp.OpenProject(win);
    }

    public string Prettify(string text)
    {
        return PlumApp.Prettify(text);
    }

    public void Transform(double a, double b)
    {
        if (MainEntitiesState.SelectedItem is Bone bone)
        {
            PlumApp.Transform(a, b);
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
        ViewModelFactory viewModelFactory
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
                PlumApp.AddBone(selectedItem);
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
                PlumApp.DeleteRes(res);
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
            PlumApp.DeleteBone(CurrentBone);
        });
        AddAnimation = new Command(_ =>
        {
            PlumApp.AddAnimation();
        });
        AddSkin = new Command(_ =>
        {
            PlumApp.AddSkin();
        });
        DeleteAnimation = new Command(_ =>
        {
            PlumApp.DeleteAnimation();
        });
        DeleteSkin = new Command(_ =>
        {
            PlumApp.DeleteSkin();
        });

        SaveProject = new Command(_ =>
        {
            bool isSuccess = PlumApp.SaveProject();
            if (isSuccess)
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
            PlumApp.AddKeyFrame();
        });
        DeleteKeyFrame = new Command(_ =>
        {
            PlumApp.DeleteKeyFrame();
        });

        PlayAnim = new Command(_ =>
        {
            PlumApp.RunAnimation();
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
            PlumApp.Undo();
        });
        Redo = new Command(_ =>
        {
            PlumApp.Redo();
        });
    }
}
