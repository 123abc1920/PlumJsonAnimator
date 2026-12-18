using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Models.Common;
using PlumJsonAnimator.Common.Interfaces;

namespace PlumJsonAnimator.Models.Easing;

class LinearEasing : IEasing
{
    private List<double> _keyMap = new List<double>();
    public List<double> KeysMap
    {
        get => _keyMap;
    }

    public EasingTypes EasingType { get; } = EasingTypes.LINEAR;

    public void DrawLine(DrawingContext context, PointModel p1, PointModel p2, Brush brush)
    {
        context.DrawLine(new Pen(brush, 1), new Point(p1.X, p1.Y), new Point(p2.X, p2.Y));
    }

    public double Ease(double t)
    {
        return Math.Max(0, Math.Min(1, t));
    }
}
