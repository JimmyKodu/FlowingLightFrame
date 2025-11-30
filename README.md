# FlowingLightFrame

使用 Avalonia UI 实现的流光边框效果控件，复刻了 HTML 版本的 PS5/Switch 风格流光边框动画。

## 效果展示 / Demo

![流光边框演示](https://github.com/user-attachments/assets/30c92e9a-98a2-41bd-8382-4d575212678d)

支持三种预设样式：
- **PS5 蓝白风格** - 克制、高级的蓝白渐变
- **全彩 RGB 风格** - 电竞风格的彩虹渐变
- **Joy-Con 霓虹红蓝** - 带模糊光晕的霓虹效果

## 使用方法 / Usage

### 1. 添加命名空间

```xml
xmlns:controls="using:FlowingLightFrame.Controls"
```

### 2. 使用控件

```xml
<controls:FlowingLightBorder 
    BorderStyle="PS5BlueWhite"
    Width="300" Height="170"
    GlowCornerRadius="10"
    GlowBorderThickness="4"
    RotationSpeed="2"
    AlwaysGlow="False"
    InnerBackground="#252525">
    <TextBlock Text="Your Content Here" />
</controls:FlowingLightBorder>
```

## 属性说明 / Properties

| 属性 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `BorderStyle` | `FlowingLightStyle` | `PS5BlueWhite` | 流光样式：PS5BlueWhite, Rainbow, NeonRedBlue, Custom |
| `GlowBorderThickness` | `double` | `4.0` | 发光边框的宽度 |
| `GlowCornerRadius` | `GlowCornerRadius` | `10` | 边框圆角半径 |
| `InnerBackground` | `IBrush` | `#252525` | 内部内容区域背景色 |
| `RotationSpeed` | `double` | `2.0` | 旋转速度（每帧度数） |
| `AlwaysGlow` | `bool` | `false` | 是否始终显示发光效果（否则仅悬停/聚焦时显示） |
| `BlurRadius` | `double` | `0.0` | 模糊半径（用于霓虹效果） |

## 构建和运行 / Build and Run

```bash
cd src
dotnet build
dotnet run
```

## 技术实现 / Technical Implementation

- 使用 `ConicGradientBrush` 实现锥形渐变
- 使用 `DispatcherTimer` 驱动旋转动画（~60fps）
- 鼠标悬停/聚焦时触发渐显动画
- 支持自定义渐变颜色和动画参数

## 许可证 / License

MIT License