using System;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;

namespace FlowingLightFrame.Controls;

/// <summary>
/// A custom control that displays a flowing light border effect around its content.
/// The effect is similar to PS5/Switch style animated gradient borders.
/// </summary>
public class FlowingLightBorder : ContentControl
{
    private double _rotationAngle;
    private DispatcherTimer? _animationTimer;
    private bool _isHovered;
    private bool _isFocused;
    private double _currentOpacity;
    private const double OpacityAnimationSpeed = 0.08;
    private static readonly SolidColorBrush DefaultInnerBrush = new(Color.Parse("#252525"));

    /// <summary>
    /// Defines the BorderStyle property which determines the color scheme of the flowing light effect.
    /// </summary>
    public static readonly StyledProperty<FlowingLightStyle> BorderStyleProperty =
        AvaloniaProperty.Register<FlowingLightBorder, FlowingLightStyle>(nameof(BorderStyle), FlowingLightStyle.PS5BlueWhite);

    /// <summary>
    /// Defines the BorderThickness property which sets the width of the glowing border.
    /// </summary>
    public static readonly StyledProperty<double> GlowBorderThicknessProperty =
        AvaloniaProperty.Register<FlowingLightBorder, double>(nameof(GlowBorderThickness), 4.0);

    /// <summary>
    /// Defines the GlowCornerRadius property for the border corner radius.
    /// </summary>
    public static readonly StyledProperty<CornerRadius> GlowCornerRadiusProperty =
        AvaloniaProperty.Register<FlowingLightBorder, CornerRadius>(nameof(GlowCornerRadius), new CornerRadius(10));

    /// <summary>
    /// Defines the InnerBackground property for the content area background.
    /// </summary>
    public static readonly StyledProperty<IBrush?> InnerBackgroundProperty =
        AvaloniaProperty.Register<FlowingLightBorder, IBrush?>(nameof(InnerBackground));

    /// <summary>
    /// Defines the RotationSpeed property (degrees per frame at 60fps).
    /// </summary>
    public static readonly StyledProperty<double> RotationSpeedProperty =
        AvaloniaProperty.Register<FlowingLightBorder, double>(nameof(RotationSpeed), 2.0);

    /// <summary>
    /// Defines whether the glow effect should always be visible or only on hover/focus.
    /// </summary>
    public static readonly StyledProperty<bool> AlwaysGlowProperty =
        AvaloniaProperty.Register<FlowingLightBorder, bool>(nameof(AlwaysGlow), false);

    /// <summary>
    /// Defines the blur radius for neon-style effects.
    /// </summary>
    public static readonly StyledProperty<double> BlurRadiusProperty =
        AvaloniaProperty.Register<FlowingLightBorder, double>(nameof(BlurRadius), 0.0);

    /// <summary>
    /// Gets or sets the style of the flowing light border.
    /// </summary>
    public FlowingLightStyle BorderStyle
    {
        get => GetValue(BorderStyleProperty);
        set => SetValue(BorderStyleProperty, value);
    }

    /// <summary>
    /// Gets or sets the thickness of the glowing border.
    /// </summary>
    public double GlowBorderThickness
    {
        get => GetValue(GlowBorderThicknessProperty);
        set => SetValue(GlowBorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius for the glow border.
    /// </summary>
    public CornerRadius GlowCornerRadius
    {
        get => GetValue(GlowCornerRadiusProperty);
        set => SetValue(GlowCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the inner background brush.
    /// </summary>
    public IBrush? InnerBackground
    {
        get => GetValue(InnerBackgroundProperty);
        set => SetValue(InnerBackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the rotation speed in degrees per frame.
    /// </summary>
    public double RotationSpeed
    {
        get => GetValue(RotationSpeedProperty);
        set => SetValue(RotationSpeedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the glow effect is always visible.
    /// </summary>
    public bool AlwaysGlow
    {
        get => GetValue(AlwaysGlowProperty);
        set => SetValue(AlwaysGlowProperty, value);
    }

    /// <summary>
    /// Gets or sets the blur radius for neon effects.
    /// </summary>
    public double BlurRadius
    {
        get => GetValue(BlurRadiusProperty);
        set => SetValue(BlurRadiusProperty, value);
    }

    public FlowingLightBorder()
    {
        Focusable = true;
        ClipToBounds = true;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        StartAnimation();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        StopAnimation();
    }

    private void StartAnimation()
    {
        if (_animationTimer != null) return;

        _animationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16) // ~60fps
        };
        _animationTimer.Tick += OnAnimationTick;
        _animationTimer.Start();
    }

    private void StopAnimation()
    {
        if (_animationTimer == null) return;

        _animationTimer.Stop();
        _animationTimer.Tick -= OnAnimationTick;
        _animationTimer = null;
    }

    private void OnAnimationTick(object? sender, EventArgs e)
    {
        _rotationAngle = (_rotationAngle + RotationSpeed) % 360;

        // Animate opacity
        double targetOpacity = (_isHovered || _isFocused || AlwaysGlow) ? 1.0 : 0.0;
        if (Math.Abs(_currentOpacity - targetOpacity) > 0.01)
        {
        _currentOpacity += Math.Sign(targetOpacity - _currentOpacity) * OpacityAnimationSpeed;
            _currentOpacity = Math.Clamp(_currentOpacity, 0.0, 1.0);
        }
        else
        {
            _currentOpacity = targetOpacity;
        }

        InvalidateVisual();
    }

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        _isHovered = true;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        _isHovered = false;
    }

    protected override void OnGotFocus(GotFocusEventArgs e)
    {
        base.OnGotFocus(e);
        _isFocused = true;
    }

    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        _isFocused = false;
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(0, 0, Bounds.Width, Bounds.Height);
        var thickness = GlowBorderThickness;
        var cornerRadius = GlowCornerRadius;

        // Draw the rotating gradient border
        if (_currentOpacity > 0.01)
        {
            var gradientBrush = CreateConicGradientBrush();
            var outerRect = new RoundedRect(bounds, cornerRadius);

            using (context.PushOpacity(_currentOpacity))
            {
                // Apply blur effect for neon style
                if (BlurRadius > 0)
                {
                    // Draw multiple layers with slight offsets for blur effect
                    for (int i = 0; i < 3; i++)
                    {
                        double offset = (i + 1) * (BlurRadius / 3);
                        var blurBounds = bounds.Inflate(offset);
                        var blurRect = new RoundedRect(blurBounds, 
                            new CornerRadius(
                                cornerRadius.TopLeft + offset,
                                cornerRadius.TopRight + offset,
                                cornerRadius.BottomRight + offset,
                                cornerRadius.BottomLeft + offset));
                        
                        using (context.PushOpacity(0.3 - i * 0.08))
                        {
                            context.DrawRectangle(gradientBrush, null, blurRect);
                        }
                    }
                }

                context.DrawRectangle(gradientBrush, null, outerRect);
            }
        }

        // Draw the inner background
        var innerBounds = bounds.Deflate(thickness);
        var innerRadius = new CornerRadius(
            Math.Max(0, cornerRadius.TopLeft - thickness),
            Math.Max(0, cornerRadius.TopRight - thickness),
            Math.Max(0, cornerRadius.BottomRight - thickness),
            Math.Max(0, cornerRadius.BottomLeft - thickness));
        var innerRect = new RoundedRect(innerBounds, innerRadius);

        var innerBrush = InnerBackground ?? DefaultInnerBrush;
        context.DrawRectangle(innerBrush, null, innerRect);

        base.Render(context);
    }

    private ConicGradientBrush CreateConicGradientBrush()
    {
        var brush = new ConicGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            Angle = _rotationAngle
        };

        switch (BorderStyle)
        {
            case FlowingLightStyle.PS5BlueWhite:
                // Blue -> White -> Blue (PS5 style)
                brush.GradientStops.Add(new GradientStop(Color.Parse("#0070d1"), 0.0));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ffffff"), 0.39)); // 140/360
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ffffff"), 0.61)); // 220/360
                brush.GradientStops.Add(new GradientStop(Color.Parse("#0070d1"), 1.0));
                break;

            case FlowingLightStyle.Rainbow:
                // Full spectrum rainbow (RGB gaming style)
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ff0000"), 0.0));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ff7f00"), 0.14));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ffff00"), 0.28));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#00ff00"), 0.42));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#00ffff"), 0.57));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#0000ff"), 0.71));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#8b00ff"), 0.85));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ff0000"), 1.0));
                break;

            case FlowingLightStyle.NeonRedBlue:
                // Joy-Con neon red/blue style
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ff0055"), 0.0));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#00aaff"), 0.5));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ff0055"), 1.0));
                break;

            case FlowingLightStyle.Custom:
            default:
                // Default to PS5 style
                brush.GradientStops.Add(new GradientStop(Color.Parse("#0070d1"), 0.0));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#ffffff"), 0.5));
                brush.GradientStops.Add(new GradientStop(Color.Parse("#0070d1"), 1.0));
                break;
        }

        return brush;
    }
}

/// <summary>
/// Defines the available styles for the flowing light border effect.
/// </summary>
public enum FlowingLightStyle
{
    /// <summary>
    /// PS5 style blue and white gradient.
    /// </summary>
    PS5BlueWhite,

    /// <summary>
    /// Full spectrum rainbow gradient (RGB gaming style).
    /// </summary>
    Rainbow,

    /// <summary>
    /// Nintendo Switch Joy-Con neon red and blue gradient with blur effect.
    /// </summary>
    NeonRedBlue,

    /// <summary>
    /// Custom gradient (use with custom gradient stops).
    /// </summary>
    Custom
}
