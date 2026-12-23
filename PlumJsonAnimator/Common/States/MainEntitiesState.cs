using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.DTO;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.States;

public partial class MainEntitiesState : ObservableObject
{
    public Control? Canvas { get; set; }
    public JsonError? JsonError { get; set; }
    private IPresentableItem? _selectedItem = null;
    public IPresentableItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (_selectedItem != value)
            {
                InfoPanelDTO? dto = null;
                if (_selectedItem is not null)
                {
                    dto = _selectedItem.GetInfoPanelDTO();
                    dto.MainEntitiesState = this;
                }

                _selectedItem = value;

                if (_selectedItem is not null)
                {
                    _panelState.CurrentInfoPanel = _infoPanelFactory.Create(
                        dto ?? new InfoPanelDTO { MainEntitiesState = this },
                        _selectedItem.PanelType
                    );
                }
                else
                {
                    _panelState.CurrentInfoPanel = null;
                }
            }
        }
    }
    private Project? _currentProject;
    public Project? CurrentProject
    {
        get => _currentProject;
        set
        {
            if (_currentProject != value)
            {
                _currentProject = value;
                OnPropertyChanged(nameof(CurrentProject));
            }
        }
    }
    public CaptureArea? CaptureArea { get; set; }

    public IImmutableBrush GetDotBoneColor(Bone b)
    {
        if (SelectedItem == b)
        {
            return AppColors.Red;
        }

        return AppColors.Green;
    }

    public IImmutableBrush GetLineBoneColor(Bone b)
    {
        if (SelectedItem == b)
        {
            return AppColors.Blue;
        }

        return AppColors.Aqua;
    }

    public bool IsSlotSelected(Slot slot)
    {
        if (SelectedItem == slot)
        {
            return true;
        }

        return false;
    }

    private PanelState _panelState;
    private InfoPanelFactory _infoPanelFactory;

    public MainEntitiesState(
        LocalizationService localizationService,
        PanelState panelState,
        InfoPanelFactory infoPanelFactory
    )
    {
        JsonError = new JsonError(localizationService);
        _panelState = panelState;
        _infoPanelFactory = infoPanelFactory;
    }
}
