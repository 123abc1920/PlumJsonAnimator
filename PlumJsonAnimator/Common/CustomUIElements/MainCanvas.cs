using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.CustomUIElements;

public class MainCanvas : Control
{
    public static readonly StyledProperty<MainEntitiesState?> MainEntitiesStateProperty =
        AvaloniaProperty.Register<MainCanvas, MainEntitiesState?>(nameof(MainEntitiesState));
    public MainEntitiesState? MainEntitiesState
    {
        get => GetValue(MainEntitiesStateProperty);
        set => SetValue(MainEntitiesStateProperty, value);
    }

    public static readonly StyledProperty<ProgramState?> ProgramStateProperty =
        AvaloniaProperty.Register<MainCanvas, ProgramState?>(nameof(ProgramState));

    public ProgramState? ProgramState
    {
        get => GetValue(ProgramStateProperty);
        set => SetValue(ProgramStateProperty, value);
    }

    public static readonly StyledProperty<JsonValidator?> JsoValidatorProperty =
        AvaloniaProperty.Register<MainCanvas, JsonValidator?>(nameof(JsonValidator));
    public JsonValidator? JsonValidator
    {
        get => GetValue(JsoValidatorProperty);
        set => SetValue(JsoValidatorProperty, value);
    }

    public static readonly StyledProperty<JsonCode?> JsonCodeProperty = AvaloniaProperty.Register<
        MainCanvas,
        JsonCode?
    >(nameof(JsonCode));

    public JsonCode? JsonCode
    {
        get => GetValue(JsonCodeProperty);
        set => SetValue(JsonCodeProperty, value);
    }

    static MainCanvas()
    {
        AffectsRender<MainCanvas>(MainEntitiesStateProperty);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        context.FillRectangle(Brushes.Transparent, new Rect(0, 0, Bounds.Width, Bounds.Height));

        if (MainEntitiesState == null)
            return;

        using (
            context.PushTransform(Matrix.CreateTranslation(Bounds.Width / 2.0, Bounds.Height / 2.0))
        )
        {
            RedrawCanvas(context, ProgramState.DrawBones);
            MainEntitiesState.SelectedItem?.Draw(context);
        }
        if (ProgramState.CaptureMode)
        {
            MainEntitiesState?.CaptureArea?.DrawCaptureArea(context);
        }
    }

    public void RedrawCanvas(DrawingContext context, bool isDrawBone)
    {
        MainEntitiesState?.CurrentProject?.DrawSlots(context);
        MainEntitiesState?.CurrentProject?.MainSkeleton?.RecalculateBones();
        if (isDrawBone)
        {
            MainEntitiesState?.CurrentProject?.MainSkeleton?.DrawSkeleton(context);
        }
    }
}
