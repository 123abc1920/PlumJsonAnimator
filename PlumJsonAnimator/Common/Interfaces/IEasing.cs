using System.Collections.Generic;
using Avalonia.Media;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Models.Common;

namespace PlumJsonAnimator.Common.Interfaces;

public interface IEasing
{
    EasingTypes EasingType { get; }

    List<double> KeysMap { get; }

    double Ease(double t);

    void DrawLine(DrawingContext context, PointModel p1, PointModel p2, Brush brush);
}
