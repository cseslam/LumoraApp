using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LumoraApp.Models
{
    public enum IconCategory
    {
        All,
        Nav,
        Window,
        Actions,
        Status,
        Social
    }

    public sealed class IconCatalogEntry
    {
        public string Id { get; init; } = "";
        public IconCategory Category { get; init; }
        public string NameAr { get; init; } = "";
        public string NameEn { get; init; } = "";
        public string SourceProject { get; init; } = "";
        public string PathData { get; init; } = "";
        public bool IsStroke { get; init; }
        public double StrokeWidth { get; init; } = 1.6;
        public bool KeepLtr { get; init; } = true;

        public bool IsComposite { get; init; }
        public string CompositeXaml { get; init; } = "";
        public Func<UIElement>? CompositePreviewBuilder { get; init; }
    }

    public sealed class IconDisplayItem
    {
        public string Id { get; init; } = "";
        public string Title { get; init; } = "";
        public string SourceProject { get; init; } = "";
        public bool IsComposite { get; init; }
        public string ModeBadge => IsComposite ? "Composite" : (IsStroke ? "Stroke" : "Fill");
        public string PathData { get; init; } = "";
        public string CompositeXaml { get; init; } = "";
        public bool IsStroke { get; init; }
        public double StrokeWidth { get; init; } = 1.6;
        public bool KeepLtr { get; init; } = true;
        public string CopyDataLabel { get; init; } = "Data";
        public string CopyXamlLabel { get; init; } = "XAML";

        internal Func<UIElement>? CompositePreviewBuilder { get; init; }

        private Geometry? _geometry;
        public Geometry PreviewGeometry
        {
            get
            {
                if (IsComposite)
                    return Geometry.Empty;

                if (_geometry == null)
                {
                    var g = Geometry.Parse(PathData);
                    if (g.CanFreeze) g.Freeze();
                    _geometry = g;
                }
                return _geometry;
            }
        }

        public UIElement? CompositePreview => IsComposite ? CompositePreviewBuilder?.Invoke() : null;

        public FlowDirection PreviewFlowDirection => FlowDirection.LeftToRight;

        public string BuildReadyXaml()
        {
            if (IsComposite && !string.IsNullOrWhiteSpace(CompositeXaml))
                return CompositeXaml;

            string ltrAttr = KeepLtr ? " FlowDirection=\"LeftToRight\"" : "";
            if (IsStroke)
            {
                string st = StrokeWidth.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
                return $"<Path Data=\"{PathData}\" Fill=\"Transparent\" Stroke=\"{{DynamicResource TextPrimary}}\" StrokeThickness=\"{st}\" StrokeStartLineCap=\"Round\" StrokeEndLineCap=\"Round\" StrokeLineJoin=\"Round\" Stretch=\"Uniform\" Width=\"16\" Height=\"16\"{ltrAttr}/>";
            }
            return $"<Path Data=\"{PathData}\" Fill=\"{{DynamicResource TextPrimary}}\" Stretch=\"Uniform\" Width=\"16\" Height=\"16\"{ltrAttr}/>";
        }
    }

    public sealed class IconCategoryGroup : INotifyPropertyChanged
    {
        private bool _isExpanded = true;

        public IconCategory Category { get; init; }
        public string GroupTitle { get; init; } = "";
        public string CountText { get; init; } = "";
        public List<IconDisplayItem> Items { get; init; } = new();

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public static class IconCatalog
    {
        private static readonly string SubfolderFolderPathData =
            "M11,4.66 L12.8,7.066 C13.12,7.493 13.626,7.75 14.16,7.75 H19.5 C20.88,7.75 22,8.869 22,10.25 V17.5 C22,18.88 20.88,20 19.5,20 H4.5 C3.12,20 2,18.88 2,17.5 V6.5 C2,5.119 3.12,4 4.5,4 H10 Q10.5,4 11,4.66 Z";

        private static UIElement BuildSubfolderCompositePreview()
        {
            var canvas = new Canvas { Width = 24, Height = 24 };

            var arc = new Path
            {
                Data = Geometry.Parse("M 4,14 A 7,7 0 0 0 10,20"),
                StrokeThickness = 2.5,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Fill = Brushes.Transparent
            };
            arc.SetResourceReference(Shape.StrokeProperty, "TextPrimary");
            canvas.Children.Add(arc);

            TransformGroup MakeFolderTransform(double tx, double ty)
            {
                var tg = new TransformGroup();
                tg.Children.Add(new ScaleTransform(0.55, 0.55));
                tg.Children.Add(new TranslateTransform(tx, ty));
                return tg;
            }

            var topFolder = new Path
            {
                Data = Geometry.Parse(SubfolderFolderPathData),
                RenderTransform = MakeFolderTransform(1, 1)
            };
            topFolder.SetResourceReference(Shape.FillProperty, "TextPrimary");
            canvas.Children.Add(topFolder);

            var cutout = new Path
            {
                Data = Geometry.Parse(SubfolderFolderPathData),
                Fill = Brushes.Transparent,
                StrokeThickness = 4,
                StrokeLineJoin = PenLineJoin.Round,
                RenderTransform = MakeFolderTransform(9, 9)
            };
            cutout.SetResourceReference(Shape.StrokeProperty, "CardBackground");
            canvas.Children.Add(cutout);

            var bottomFolder = new Path
            {
                Data = Geometry.Parse(SubfolderFolderPathData),
                StrokeThickness = 1.5,
                StrokeLineJoin = PenLineJoin.Round,
                RenderTransform = MakeFolderTransform(9, 9)
            };
            bottomFolder.SetResourceReference(Shape.FillProperty, "TextPrimary");
            bottomFolder.SetResourceReference(Shape.StrokeProperty, "TextPrimary");
            canvas.Children.Add(bottomFolder);

            return new Viewbox
            {
                Width = 22,
                Height = 22,
                FlowDirection = FlowDirection.LeftToRight,
                Child = canvas
            };
        }

        private static UIElement BuildHddCompositePreview()
        {
            var canvas = new Canvas { Width = 20, Height = 20 };

            var box = new Rectangle
            {
                Width = 20,
                Height = 12,
                RadiusX = 1.5,
                RadiusY = 1.5,
                StrokeThickness = 1.5,
                Fill = Brushes.Transparent
            };
            box.SetResourceReference(Shape.StrokeProperty, "TextPrimary");
            Canvas.SetLeft(box, 0);
            Canvas.SetTop(box, 4);
            canvas.Children.Add(box);

            var line = new Path
            {
                Data = Geometry.Parse("M 4 10 L 11 10"),
                StrokeThickness = 1.5,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            line.SetResourceReference(Shape.StrokeProperty, "AccentBrush");
            canvas.Children.Add(line);

            var led = new Ellipse { Width = 2.5, Height = 2.5 };
            led.SetResourceReference(Shape.FillProperty, "AccentBrush");
            Canvas.SetLeft(led, 14.5);
            Canvas.SetTop(led, 8.75);
            canvas.Children.Add(led);

            return new Viewbox
            {
                Width = 22,
                Height = 22,
                FlowDirection = FlowDirection.LeftToRight,
                Child = canvas
            };
        }

        private static UIElement BuildSpeakerCompositePreview()
        {
            var canvas = new Canvas { Width = 16, Height = 16 };

            var body = new Path
            {
                Data = Geometry.Parse("M 2 5.5 L 5 5.5 L 8.5 2.5 L 8.5 13.5 L 5 10.5 L 2 10.5 Z")
            };
            body.SetResourceReference(Shape.FillProperty, "TextPrimary");
            canvas.Children.Add(body);

            var wave = new Path
            {
                Data = Geometry.Parse("M 11.5 5.5 L 11.5 10.5"),
                StrokeThickness = 1.5,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            wave.SetResourceReference(Shape.StrokeProperty, "TextPrimary");
            canvas.Children.Add(wave);

            return new Viewbox
            {
                Width = 20,
                Height = 20,
                FlowDirection = FlowDirection.LeftToRight,
                Child = canvas
            };
        }

        public static readonly IReadOnlyList<IconCatalogEntry> All = new List<IconCatalogEntry>
        {
            // =========================================================================
            // 1. NAVIGATION, BRANDING & LAYOUT
            // =========================================================================
            new() {
                Id = "LumoraAppIcon", Category = IconCategory.Nav,
                NameAr = "شعار المكعب ثلاثي الأبعاد (حواف ناعمة)", NameEn = "3D Cube Brand Logo (Rounded)",
                SourceProject = "Lumora",
                PathData = "M14.7,2.75 Q16,2 17.3,2.75 L26.7,8.25 Q28,9 28,10.5 V21.5 Q28,23 26.7,23.75 L17.3,29.25 Q16,30 14.7,29.25 L5.3,23.75 Q4,23 4,21.5 V10.5 Q4,9 5.3,8.25 Z M15.1,6.56 L8.9,10.44 Q8,11 8.9,11.56 L15.1,15.44 Q16,16 16.9,15.44 L23.1,11.56 Q24,11 23.1,10.44 L16.9,6.56 Q16,6 15.1,6.56 Z M7,14.5 Q7,13.5 7.86,14.01 L13.64,17.49 Q14.5,18 14.5,19 V25.5 Q14.5,26.5 13.67,25.95 L7.83,22.05 Q7,21.5 7,20.5 Z M17.5,19 Q17.5,18 18.36,17.49 L24.14,14.01 Q25,13.5 25,14.5 V20.5 Q25,21.5 24.17,22.05 L18.33,25.95 Q17.5,26.5 17.5,25.5 Z"
            },
            new() {
                Id = "LumoraAppIcon_Sharp", Category = IconCategory.Nav,
                NameAr = "شعار المكعب ثلاثي الأبعاد (زوايا حادة)", NameEn = "3D Cube Brand Logo (Sharp)",
                SourceProject = "Lumora",
                PathData = "M16,2 L28,9 L28,23 L16,30 L4,23 L4,9 Z M16,6 L8,11 L16,16 L24,11 Z M7,13.5 L14.5,18 L14.5,26.5 L7,21.5 Z M17.5,18 L25,13.5 L25,21.5 L17.5,26.5 Z"
            },
            new() {
                Id = "Icon_Showcase", Category = IconCategory.Nav,
                NameAr = "لوحة التحكم (زوايا حادة)", NameEn = "Dashboard (Sharp Corners)",
                SourceProject = "Lumora",
                PathData = "M3,3 H11 V13 H3 Z M3,15 H11 V21 H3 Z M13,3 H21 V9 H13 Z M13,11 H21 V21 H13 Z"
            },
            new() {
                Id = "Icon_Dashboard_Soft", Category = IconCategory.Nav,
                NameAr = "لوحة التحكم (انحناء طفيف 0.5)", NameEn = "Dashboard (Rounded 0.5)",
                SourceProject = "KeyStatus",
                PathData = "M3.5,3 H10.5 A0.5,0.5 0 0 1 11,3.5 V12.5 A0.5,0.5 0 0 1 10.5,13 H3.5 A0.5,0.5 0 0 1 3,12.5 V3.5 A0.5,0.5 0 0 1 3.5,3 Z M3.5,15 H10.5 A0.5,0.5 0 0 1 11,15.5 V20.5 A0.5,0.5 0 0 1 10.5,21 H3.5 A0.5,0.5 0 0 1 3,20.5 V15.5 A0.5,0.5 0 0 1 3.5,15 Z M13.5,3 H20.5 A0.5,0.5 0 0 1 21,3.5 V8.5 A0.5,0.5 0 0 1 20.5,9 H13.5 A0.5,0.5 0 0 1 13,8.5 V3.5 A0.5,0.5 0 0 1 13.5,3 Z M13.5,11 H20.5 A0.5,0.5 0 0 1 21,11.5 V20.5 A0.5,0.5 0 0 1 20.5,21 H13.5 A0.5,0.5 0 0 1 13,20.5 V11.5 A0.5,0.5 0 0 1 13.5,11 Z"
            },
            new() {
                Id = "Icon_Dashboard_Round", Category = IconCategory.Nav,
                NameAr = "لوحة التحكم (انحناء 1.5)", NameEn = "Dashboard (Rounded 1.5)",
                SourceProject = "KeyStatus",
                PathData = "M4.5,3 H9.5 A1.5,1.5 0 0 1 11,4.5 V11.5 A1.5,1.5 0 0 1 9.5,13 H4.5 A1.5,1.5 0 0 1 3,11.5 V4.5 A1.5,1.5 0 0 1 4.5,3 Z M4.5,15 H9.5 A1.5,1.5 0 0 1 11,16.5 V19.5 A1.5,1.5 0 0 1 9.5,21 H4.5 A1.5,1.5 0 0 1 3,19.5 V16.5 A1.5,1.5 0 0 1 4.5,15 Z M14.5,3 H19.5 A1.5,1.5 0 0 1 21,4.5 V7.5 A1.5,1.5 0 0 1 19.5,9 H14.5 A1.5,1.5 0 0 1 13,7.5 V4.5 A1.5,1.5 0 0 1 14.5,3 Z M14.5,11 H19.5 A1.5,1.5 0 0 1 21,12.5 V19.5 A1.5,1.5 0 0 1 19.5,21 H14.5 A1.5,1.5 0 0 1 13,19.5 V12.5 A1.5,1.5 0 0 1 14.5,11 Z"
            },
            new() {
                Id = "Icon_Apps", Category = IconCategory.Nav,
                NameAr = "التطبيقات (4 مربعات دائرية)", NameEn = "Applications (4 Rounded Tiles)",
                SourceProject = "Lumora",
                PathData = "M4.3,2.5 H9.2 A1.8,1.8 0 0,1 11,4.3 V9.2 A1.8,1.8 0 0,1 9.2,11 H4.3 A1.8,1.8 0 0,1 2.5,9.2 V4.3 A1.8,1.8 0 0,1 4.3,2.5 Z M14.8,2.5 H19.7 A1.8,1.8 0 0,1 21.5,4.3 V9.2 A1.8,1.8 0 0,1 19.7,11 H14.8 A1.8,1.8 0 0,1 13,9.2 V4.3 A1.8,1.8 0 0,1 14.8,2.5 Z M4.3,13 H9.2 A1.8,1.8 0 0,1 11,14.8 V19.7 A1.8,1.8 0 0,1 9.2,21.5 H4.3 A1.8,1.8 0 0,1 2.5,19.7 V14.8 A1.8,1.8 0 0,1 4.3,13 Z M14.8,13 H19.7 A1.8,1.8 0 0,1 21.5,14.8 V19.7 A1.8,1.8 0 0,1 19.7,21.5 H14.8 A1.8,1.8 0 0,1 13,19.7 V14.8 A1.8,1.8 0 0,1 14.8,13 Z"
            },
            new() {
                Id = "Icon_SidebarLab", Category = IconCategory.Nav,
                NameAr = "تخطيط الشريط الجانبي", NameEn = "Sidebar Layout",
                SourceProject = "Lumora",
                PathData = "M4,3 H20 A2,2 0 0,1 22,5 V19 A2,2 0 0,1 20,21 H4 A2,2 0 0,1 2,19 V5 A2,2 0 0,1 4,3 M9,5 V19 H20 V5 H9 Z"
            },
            new() {
                Id = "Icon_Hamburger_Full", Category = IconCategory.Nav,
                NameAr = "قائمة همبرجر (ثلاثية)", NameEn = "Hamburger Menu (Full)",
                SourceProject = "KeyStatus",
                PathData = "M 1,3 H 17 M 1,8.5 H 17 M 1,14 H 17",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Icon_Hamburger_Staggered", Category = IconCategory.Nav,
                NameAr = "قائمة همبرجر (متدرجة)", NameEn = "Hamburger Menu (Staggered)",
                SourceProject = "KeyStatus",
                PathData = "M 1,3 H 17 M 1,8.5 H 13 M 1,14 H 9",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Icon_Guide", Category = IconCategory.Nav,
                NameAr = "الطبقات / البنية المعمارية (3 طبقات - حواف ناعمة)", NameEn = "Layers / Architecture (3 Layers - Rounded)",
                SourceProject = "Lumora",
                PathData = "M10.8,2.6 Q12,1.8 13.2,2.6 L20.4,7.4 Q21.5,8.2 20.4,9.0 L13.2,13.8 Q12,14.6 10.8,13.8 L3.6,9.0 Q2.5,8.2 3.6,7.4 Z M3.4,12.2 A0.9,0.9 0 0,1 4.6,12.0 L12,16.9 L19.4,12.0 A0.9,0.9 0 1,1 20.4,13.5 L12.7,18.6 Q12,19.1 11.3,18.6 L3.6,13.5 A0.9,0.9 0 0,1 3.4,12.2 Z M3.4,16.2 A0.9,0.9 0 0,1 4.6,16.0 L12,20.9 L19.4,16.0 A0.9,0.9 0 1,1 20.4,17.5 L12.7,22.6 Q12,23.1 11.3,22.6 L3.6,17.5 A0.9,0.9 0 0,1 3.4,16.2 Z"
            },
            new() {
                Id = "Icon_Guide_Sharp", Category = IconCategory.Nav,
                NameAr = "الطبقات / البنية المعمارية (3 طبقات - زوايا حادة)", NameEn = "Layers / Architecture (3 Layers - Sharp)",
                SourceProject = "Lumora",
                PathData = "M12,2.2 L21,8.2 L12,14.2 L3,8.2 Z M4.6,11.5 L12,16.4 L19.4,11.5 L21,12.5 L12,18.5 L3,12.5 Z M4.6,15.8 L12,20.7 L19.4,15.8 L21,16.8 L12,22.8 L3,16.8 Z"
            },
            new() {
                Id = "Icon_Layers2", Category = IconCategory.Nav,
                NameAr = "الطبقات (طبقتان - حواف ناعمة)", NameEn = "Layers (2 Layers - Rounded)",
                SourceProject = "Lumora",
                PathData = "M10.7,3.5 Q12,2.6 13.3,3.5 L20.4,8.6 Q21.5,9.4 20.4,10.2 L13.3,15.3 Q12,16.2 10.7,15.3 L3.6,10.2 Q2.5,9.4 3.6,8.6 Z M3.4,13.6 A1.0,1.0 0 0,1 4.7,13.3 L12,18.5 L19.3,13.3 A1.0,1.0 0 1,1 20.5,14.9 L12.8,20.4 Q12,21.0 11.2,20.4 L3.5,14.9 A1.0,1.0 0 0,1 3.4,13.6 Z"
            },
            new() {
                Id = "Icon_Layers2_Sharp", Category = IconCategory.Nav,
                NameAr = "الطبقات (طبقتان - زوايا حادة)", NameEn = "Layers (2 Layers - Sharp)",
                SourceProject = "Lumora",
                PathData = "M12,16 L19.36,10.27 L21,9 L12,2 L3,9 L4.63,10.27 Z M12,18.54 L4.62,12.81 L3,14.07 L12,21.07 L21,14.07 L19.37,12.8 Z"
            },
            new() {
                Id = "Icon_Icons", Category = IconCategory.Nav,
                NameAr = "الأشكال والتصنيفات الرباعية (حواف ناعمة)", NameEn = "4 Shapes / Categories (Rounded)",
                SourceProject = "Lumora",
                PathData = "M 5.55,2.75 Q 6.5,1.8 7.45,2.75 L 10.25,5.55 Q 11.2,6.5 10.25,7.45 L 7.45,10.25 Q 6.5,11.2 5.55,10.25 L 2.75,7.45 Q 1.8,6.5 2.75,5.55 Z M 6.5,4.15 L 8.85,6.5 L 6.5,8.85 L 4.15,6.5 Z M 16.86,3.29 Q 17.5,2.1 18.14,3.29 L 21.46,9.51 Q 22.1,10.7 20.75,10.7 L 14.25,10.7 Q 12.9,10.7 13.54,9.51 Z M 17.5,5.4 L 19.5,9.15 H 15.5 Z M 6.5,13.2 A 4.3,4.3 0 1,0 6.5,21.8 A 4.3,4.3 0 1,0 6.5,13.2 Z M 6.5,14.8 A 2.7,2.7 0 1,0 6.5,20.2 A 2.7,2.7 0 1,0 6.5,14.8 Z M 15.0,13.4 H 20.0 A 1.6,1.6 0 0,1 21.6,15.0 V 20.0 A 1.6,1.6 0 0,1 20.0,21.6 H 15.0 A 1.6,1.6 0 0,1 13.4,20.0 V 15.0 A 1.6,1.6 0 0,1 15.0,13.4 Z M 15.4,15.0 H 19.6 A 0.4,0.4 0 0,1 20.0,15.4 V 19.6 A 0.4,0.4 0 0,1 19.6,20.0 H 15.4 A 0.4,0.4 0 0,1 15.0,19.6 V 15.4 A 0.4,0.4 0 0,1 15.4,15.0 Z"
            },
            new() {
                Id = "Icon_Icons_Sharp", Category = IconCategory.Nav,
                NameAr = "الأشكال والتصنيفات الرباعية (زوايا حادة)", NameEn = "4 Shapes / Categories (Sharp)",
                SourceProject = "Lumora",
                PathData = "M 6.5,1.8 L 11.2,6.5 L 6.5,11.2 L 1.8,6.5 Z M 6.5,4.15 L 8.85,6.5 L 6.5,8.85 L 4.15,6.5 Z M 17.5,2.1 L 22.1,10.7 H 12.9 Z M 17.5,5.4 L 19.5,9.15 H 15.5 Z M 6.5,13.2 A 4.3,4.3 0 1,0 6.5,21.8 A 4.3,4.3 0 1,0 6.5,13.2 Z M 6.5,14.8 A 2.7,2.7 0 1,0 6.5,20.2 A 2.7,2.7 0 1,0 6.5,14.8 Z M 13.4,13.4 H 21.6 V 21.6 H 13.4 Z M 15.0,15.0 H 20.0 V 20.0 H 15.0 Z"
            },
            new() {
                Id = "Icon_Shapes3", Category = IconCategory.Nav,
                NameAr = "الأشكال والتصنيفات الثلاثية (حواف ناعمة)", NameEn = "3 Shapes / Categories (Rounded)",
                SourceProject = "Lumora",
                PathData = "M 11.35,3.08 Q 12.0,1.9 12.65,3.08 L 16.05,9.32 Q 16.7,10.5 15.35,10.5 L 8.65,10.5 Q 7.3,10.5 7.95,9.32 Z M 12.0,5.15 L 14.1,8.95 H 9.9 Z M 4.0,13.4 H 9.0 A 1.6,1.6 0 0,1 10.6,15.0 V 20.0 A 1.6,1.6 0 0,1 9.0,21.6 H 4.0 A 1.6,1.6 0 0,1 2.4,20.0 V 15.0 A 1.6,1.6 0 0,1 4.0,13.4 Z M 4.4,15.0 H 8.6 A 0.4,0.4 0 0,1 9.0,15.4 V 19.6 A 0.4,0.4 0 0,1 8.6,20.0 H 4.4 A 0.4,0.4 0 0,1 4.0,19.6 V 15.4 A 0.4,0.4 0 0,1 4.4,15.0 Z M 17.5,13.2 A 4.3,4.3 0 1,0 17.5,21.8 A 4.3,4.3 0 1,0 17.5,13.2 Z M 17.5,14.8 A 2.7,2.7 0 1,0 17.5,20.2 A 2.7,2.7 0 1,0 17.5,14.8 Z"
            },
            new() {
                Id = "Icon_Shapes3_Sharp", Category = IconCategory.Nav,
                NameAr = "الأشكال والتصنيفات الثلاثية (زوايا حادة)", NameEn = "3 Shapes / Categories (Sharp)",
                SourceProject = "Lumora",
                PathData = "M 12.0,1.9 L 16.7,10.5 H 7.3 Z M 12.0,5.15 L 14.1,8.95 H 9.9 Z M 2.4,13.4 H 10.6 V 21.6 H 2.4 Z M 4.0,15.0 H 9.0 V 20.0 H 4.0 Z M 17.5,13.2 A 4.3,4.3 0 1,0 17.5,21.8 A 4.3,4.3 0 1,0 17.5,13.2 Z M 17.5,14.8 A 2.7,2.7 0 1,0 17.5,20.2 A 2.7,2.7 0 1,0 17.5,14.8 Z"
            },
            new() {
                Id = "Icon_Home_Outline", Category = IconCategory.Nav,
                NameAr = "الرئيسية (منزل خطي)", NameEn = "Home (Outline)",
                SourceProject = "XLUnlocker",
                PathData = "M 2,9 L 10,2 L 18,9 V 18 H 13 V 12 H 7 V 18 H 2 Z",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_TrayOpenWindow", Category = IconCategory.Nav,
                NameAr = "إطار فتح نافذة التطبيق", NameEn = "Application Window Frame",
                SourceProject = "Lumora",
                PathData = "M20,2H4C2.89,2 2,2.89 2,4V20C2,21.11 2.89,22 4,22H20C21.11,22 22,21.11 22,20V4C22,2.89 21.11,2 20,2M20,20H4V8H20V20M20,6H4V4H20V6Z"
            },
            new() {
                Id = "Icon_Settings_Gear", Category = IconCategory.Nav,
                NameAr = "الإعدادات (ترس ممتلئ)", NameEn = "Settings (Filled Gear)",
                SourceProject = "KeyStatus",
                PathData = "M19.14,12.94C19.14,12.94 19.15,12.63 19.15,12.31C19.15,12 19.14,11.69 19.14,11.69L21.05,10.2C21.22,10.06 21.27,9.82 21.16,9.63L19.35,6.5C19.24,6.31 19,6.24 18.82,6.31L16.57,7.21C16.1,6.85 15.6,6.54 15.06,6.31L14.72,3.92C14.69,3.71 14.51,3.56 14.3,3.56L10.69,3.56C10.48,3.56 10.3,3.71 10.27,3.92L9.93,6.31C9.39,6.54 8.89,6.85 8.42,7.21L6.17,6.31C5.97,6.24 5.75,6.31 5.64,6.5L3.83,9.63C3.72,9.82 3.77,10.06 3.94,10.2L5.85,11.69C5.85,11.69 5.84,12 5.84,12.31C5.84,12.63 5.85,12.94 5.85,12.94L3.94,14.42C3.77,14.56 3.72,14.81 3.83,15L5.64,18.12C5.75,18.31 5.97,18.38 6.17,18.31L8.42,17.41C8.89,17.77 9.39,18.08 9.93,18.31L10.27,20.7C10.3,20.91 10.48,21.06 10.69,21.06L14.3,21.06C14.51,21.06 14.69,20.91 14.72,20.7L15.06,18.31C15.6,18.08 16.1,17.77 16.57,17.41L18.82,18.31C19,18.38 19.24,18.31 19.35,18.12L21.16,15C21.27,14.81 21.22,14.56 21.05,14.42L19.14,12.94ZM12.49,14.31C11.39,14.31 10.49,13.41 10.49,12.31C10.49,11.21 11.39,10.31 12.49,10.31C13.59,10.31 14.49,11.21 14.49,12.31C14.49,13.41 13.59,14.31 12.49,14.31Z"
            },
            new() {
                Id = "Icon_Settings_Sliders", Category = IconCategory.Nav,
                NameAr = "الإعدادات (أشرطة تحكم خطية)", NameEn = "Settings (Sliders Outline)",
                SourceProject = "XLUnlocker",
                PathData = "M 2,7 h 16 M 2,13 h 16 M 6,5 v 4 M 14,11 v 4",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_AppMenu", Category = IconCategory.Nav,
                NameAr = "قائمة شريط العنوان", NameEn = "TitleBar App Menu",
                SourceProject = "Lumora",
                PathData = "M4.5,3 H19.5 A1.5,1.5 0 0,1 21,4.5 V6 A1.5,1.5 0 0,1 19.5,7.5 H4.5 A1.5,1.5 0 0,1 3,6 V4.5 A1.5,1.5 0 0,1 4.5,3 Z M5,9.5 H15 A2,2 0 0,1 17,11.5 V19 A2,2 0 0,1 15,21 H5 A2,2 0 0,1 3,19 V11.5 A2,2 0 0,1 5,9.5 Z M6.7,12.3 H13.3 A0.9,0.9 0 0,1 14.2,13.2 A0.9,0.9 0 0,1 13.3,14.1 H6.7 A0.9,0.9 0 0,1 5.8,13.2 A0.9,0.9 0 0,1 6.7,12.3 Z M6.7,16.2 H11.3 A0.9,0.9 0 0,1 12.2,17.1 A0.9,0.9 0 0,1 11.3,18.0 H6.7 A0.9,0.9 0 0,1 5.8,17.1 A0.9,0.9 0 0,1 6.7,16.2 Z"
            },
            new() {
                Id = "Icon_Options", Category = IconCategory.Nav,
                NameAr = "خيارات وفلاتر (حلقات منحنية)", NameEn = "Tune / Options (Rounded Rings)",
                SourceProject = "Lumora",
                PathData = "M4.1,5.9 H12.1 A1.1,1.1 0 0,1 13.2,7.0 A1.1,1.1 0 0,1 12.1,8.1 H4.1 A1.1,1.1 0 0,1 3.0,7.0 A1.1,1.1 0 0,1 4.1,5.9 Z M17.6,3.8 A3.2,3.2 0 1,0 17.6,10.2 A3.2,3.2 0 1,0 17.6,3.8 Z M17.6,5.6 A1.4,1.4 0 1,1 17.6,8.4 A1.4,1.4 0 1,1 17.6,5.6 Z M11.9,15.9 H19.9 A1.1,1.1 0 0,1 21.0,17.0 A1.1,1.1 0 0,1 19.9,18.1 H11.9 A1.1,1.1 0 0,1 10.8,17.0 A1.1,1.1 0 0,1 11.9,15.9 Z M6.4,13.8 A3.2,3.2 0 1,0 6.4,20.2 A3.2,3.2 0 1,0 6.4,13.8 Z M6.4,15.6 A1.4,1.4 0 1,1 6.4,18.4 A1.4,1.4 0 1,1 6.4,15.6 Z"
            },
            new() {
                Id = "Icon_Options_Sharp", Category = IconCategory.Nav,
                NameAr = "خيارات وفلاتر (أشرطة كلاسيكية)", NameEn = "Tune / Options (Classic Bars)",
                SourceProject = "Lumora",
                PathData = "M3,17V19H9V17H3M3,5V7H13V5H3M13,21V19H21V17H13V15H11V21H13M7,9V11H3V13H7V15H9V9H7M21,13V11H11V13H21M15,9H17V7H21V5H17V3H15V9Z"
            },
            new() {
                Id = "Icon_Info_Ring", Category = IconCategory.Nav,
                NameAr = "معلومات (حلقة مفرغة)", NameEn = "Info Circle (Outlined Ring)",
                SourceProject = "XLUnlocker",
                PathData = "M11,9H13V7H11M12,20C7.59,20 4,16.41 4,12C4,7.59 7.59,4 12,4C16.41,4 20,7.59 20,12C20,16.41 16.41,20 12,20M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M11,17H13V11H11V17Z"
            },
            new() {
                Id = "Icon_Info_Solid", Category = IconCategory.Nav,
                NameAr = "معلومات / حول (دائرة ممتلئة)", NameEn = "Info Circle (Solid)",
                SourceProject = "KeyStatus",
                PathData = "M12,2C6.48,2 2,6.48 2,12C2,17.52 6.48,22 12,22C17.52,22 22,17.52 22,12C22,6.48 17.52,2 12,2ZM13,17H11V11H13V17ZM13,9H11V7H13V9Z"
            },
            new() {
                Id = "Icon_User_Card", Category = IconCategory.Nav,
                NameAr = "بطاقة المستخدم والهوية", NameEn = "User Identity Card",
                SourceProject = "XLUnlocker",
                PathData = "M 2 5 a 2 2 0 0 1 2 -2 h 16 a 2 2 0 0 1 2 2 v 14 a 2 2 0 0 1 -2 2 H 4 a 2 2 0 0 1 -2 -2 Z M 8.5 10 a 2 2 0 1 0 0 -4 a 2 2 0 0 0 0 4 Z M 5.5 15.5 c 0 -1.8 1.3 -3.2 3 -3.2 s 3 1.4 3 3.2 M 14 8 h 4 M 14 11.5 h 4 M 14 15 h 2",
                IsStroke = true, StrokeWidth = 1.7
            },
            new() {
                Id = "Icon_User_Solid", Category = IconCategory.Nav,
                NameAr = "المستخدم (ممتلئ)", NameEn = "User Avatar (Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M12 12c2.21 0 4-1.79 4-4s-1.79-4-4-4-4 1.79-4 4 1.79 4 4 4zm0 2c-2.67 0-8 1.34-8 4v2h16v-2c0-2.66-5.33-4-8-4z"
            },
            new() {
                Id = "Icon_User_Outline_Nav", Category = IconCategory.Nav,
                NameAr = "المستخدم (خطي بسيط)", NameEn = "User (Outline Nav)",
                SourceProject = "XLUnlocker",
                PathData = "M 10,2 A 4,4 0 1,1 10,10 A 4,4 0 1,1 10,2 M 3,20 C 3,14 17,14 17,20",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_User_Outline_Rounded", Category = IconCategory.Nav,
                NameAr = "المستخدم (خطي مستدير)", NameEn = "User (Outline Rounded)",
                SourceProject = "KeyStatus",
                PathData = "M 8 7 A 4 4 0 1 0 16 7 A 4 4 0 1 0 8 7 M 6 21 V 19 A 4 4 0 0 1 10 15 H 14 A 4 4 0 0 1 18 19 V 21",
                IsStroke = true, StrokeWidth = 1.8
            },

            // =========================================================================
            // 2. WINDOW CHROME, EXIT & ARROWS
            // =========================================================================
            new() {
                Id = "Geometry_Exit", Category = IconCategory.Window,
                NameAr = "خروج نهائي / طاقة (ممتلئ)", NameEn = "Power Exit (Filled)",
                SourceProject = "Lumora",
                PathData = "M13,3H11V13H13V3M17.83,5.17L16.41,6.59C17.99,7.86 19,9.81 19,12A7,7 0 0,1 12,19C8.14,19 5,15.88 5,12C5,9.81 6.01,7.86 7.58,6.58L6.17,5.17C4.23,6.82 3,9.26 3,12A9,9 0 0,0 12,21A9,9 0 0,0 21,12C21,9.26 19.77,6.82 17.83,5.17Z"
            },
            new() {
                Id = "Icon_Exit_Power_Outline", Category = IconCategory.Window,
                NameAr = "خروج / طاقة (خطي)", NameEn = "Power Off (Outline)",
                SourceProject = "XLUnlocker",
                PathData = "M 10,3 V 10 M 6,5 A 8,8 0 1,0 14,5",
                IsStroke = true, StrokeWidth = 1.7
            },
            new() {
                Id = "Icon_Exit_Door", Category = IconCategory.Window,
                NameAr = "خروج (باب وسهم)", NameEn = "Exit Door & Arrow",
                SourceProject = "KeyStatus",
                PathData = "M7,1 H1 V15 H7 M4,8 H14 M11,5 L14,8 L11,11",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Geometry_MoreDots", Category = IconCategory.Window,
                NameAr = "المزيد / ثلاث نقاط عمودية", NameEn = "More Options (Vertical 3-Dots)",
                SourceProject = "Lumora",
                PathData = "M12,16A2,2 0 0,1 14,18A2,2 0 0,1 12,20A2,2 0 0,1 10,18A2,2 0 0,1 12,16M12,10A2,2 0 0,1 14,12A2,2 0 0,1 12,14A2,2 0 0,1 10,12A2,2 0 0,1 12,10M12,4A2,2 0 0,1 14,6A2,2 0 0,1 12,8A2,2 0 0,1 10,6A2,2 0 0,1 12,4Z"
            },
            new() {
                Id = "Geometry_MoreDots_Horizontal", Category = IconCategory.Window,
                NameAr = "المزيد / ثلاث نقاط أفقية", NameEn = "More Options (Horizontal 3-Dots)",
                SourceProject = "Lumora",
                PathData = "M16,12A2,2 0 0,1 18,10A2,2 0 0,1 20,12A2,2 0 0,1 18,14A2,2 0 0,1 16,12M10,12A2,2 0 0,1 12,10A2,2 0 0,1 14,12A2,2 0 0,1 12,14A2,2 0 0,1 10,12M4,12A2,2 0 0,1 6,10A2,2 0 0,1 8,12A2,2 0 0,1 6,14A2,2 0 0,1 4,12Z"
            },
            new() {
                Id = "Geometry_Close", Category = IconCategory.Window,
                NameAr = "إغلاق (إطار 1–9)", NameEn = "Close Window (1–9)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 1,1 L 9,9 M 1,9 L 9,1",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Geometry_Close_Full", Category = IconCategory.Window,
                NameAr = "إغلاق شريط العنوان (إطار 0–10)", NameEn = "Close TitleBar (0–10)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 0,0 L 10,10 M 0,10 L 10,0",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Geometry_Minimize", Category = IconCategory.Window,
                NameAr = "تصغير النافذة", NameEn = "Minimize",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 1,5 L 9,5",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Geometry_Maximize", Category = IconCategory.Window,
                NameAr = "تكبير (زوايا ناعمة)", NameEn = "Maximize (Rounded Corners)",
                SourceProject = "XLUnlocker",
                PathData = "M 2.75 2.25 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Geometry_Maximize_Sharp", Category = IconCategory.Window,
                NameAr = "تكبير (زوايا حادة)", NameEn = "Maximize (Sharp Square)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 1,1 h 8 v 8 h -8 Z",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Geometry_Restore", Category = IconCategory.Window,
                NameAr = "استعادة حجم النافذة", NameEn = "Restore Window",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 1.625 3.375 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z M 3.375 1.625 a 0.5 0.5 0 0 1 0.5 -0.5 h 3.5 a 1.5 1.5 0 0 1 1.5 1.5 v 3.5 a 0.5 0.5 0 0 1 -0.5 0.5",
                IsStroke = true, StrokeWidth = 1.4
            },
            new() {
                Id = "Geometry_Move", Category = IconCategory.Window,
                NameAr = "نقل النافذة", NameEn = "Move Window",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 3.5 2.5 L 5 1 L 6.5 2.5 M 3.5 7.5 L 5 9 L 6.5 7.5 M 2.5 3.5 L 1 5 L 2.5 6.5 M 7.5 3.5 L 9 5 L 7.5 6.5",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Geometry_Size", Category = IconCategory.Window,
                NameAr = "تغيير الحجم — قطري (LTR)", NameEn = "Resize Diagonal (LTR)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 1 1 L 9 9 M 3 1 L 1 1 L 1 3 M 7 9 L 9 9 L 9 7",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Geometry_Size_Rtl", Category = IconCategory.Window,
                NameAr = "تغيير الحجم — قطري (RTL)", NameEn = "Resize Diagonal (RTL)",
                SourceProject = "XLUnlocker",
                PathData = "M 9 1 L 1 9 M 7 1 L 9 1 L 9 3 M 3 9 L 1 9 L 1 7",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Icon_Resize_Horizontal", Category = IconCategory.Window,
                NameAr = "تغيير الحجم — أفقي", NameEn = "Resize Horizontal",
                SourceProject = "Lumora",
                PathData = "M 1,5 H 9 M 3,3 L 1,5 L 3,7 M 7,3 L 9,5 L 7,7",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Icon_Resize_Vertical", Category = IconCategory.Window,
                NameAr = "تغيير الحجم — عمودي", NameEn = "Resize Vertical",
                SourceProject = "Lumora",
                PathData = "M 5,1 V 9 M 3,3 L 5,1 L 7,3 M 3,7 L 5,9 L 7,7",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Icon_Prev", Category = IconCategory.Window,
                NameAr = "السابق (سهم يسار)", NameEn = "Chevron Left (Prev)",
                SourceProject = "Lumora",
                PathData = "M15.41,16.58L10.83,12L15.41,7.41L14,6L8,12L14,18L15.41,16.58Z"
            },
            new() {
                Id = "Icon_Next", Category = IconCategory.Window,
                NameAr = "التالي (سهم يمين)", NameEn = "Chevron Right (Next)",
                SourceProject = "Lumora",
                PathData = "M8.59,16.58L13.17,12L8.59,7.41L10,6L16,12L10,18L8.59,16.58Z"
            },
            new() {
                Id = "Icon_ArrowForward", Category = IconCategory.Window,
                NameAr = "سهم تنفيذ للأمام", NameEn = "Arrow Forward",
                SourceProject = "XLUnlocker",
                PathData = "M4,11V13H16L10.5,18.5L11.92,19.92L19.84,12L11.92,4.08L10.5,5.5L16,11H4Z"
            },
            new() {
                Id = "Icon_Chevron_Down", Category = IconCategory.Window,
                NameAr = "سهم للأسفل (خطي)", NameEn = "Chevron Down (Stroke)",
                SourceProject = "XLUnlocker",
                PathData = "M 4 3 L 9 7 L 14 3",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_Chevron_Up", Category = IconCategory.Window,
                NameAr = "سهم للأعلى (خطي)", NameEn = "Chevron Up (Stroke)",
                SourceProject = "Lumora",
                PathData = "M 4 7 L 9 3 L 14 7",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_Chevron_Tree", Category = IconCategory.Window,
                NameAr = "سهم توسيع — يمين (خطي)", NameEn = "Expander Chevron Right",
                SourceProject = "XLUnlocker",
                PathData = "M 4 3 L 9 7 L 4 11",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_Chevron_Left", Category = IconCategory.Window,
                NameAr = "سهم طي — يسار (خطي)", NameEn = "Expander Chevron Left",
                SourceProject = "Lumora",
                PathData = "M 9 3 L 4 7 L 9 11",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_ComboArrow_Stroke", Category = IconCategory.Window,
                NameAr = "سهم قائمة منسدلة (خطي)", NameEn = "ComboBox Arrow (Stroke)",
                SourceProject = "Lumora",
                PathData = "M 0,0 L 5,5 L 10,0",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_ComboArrow_Fill", Category = IconCategory.Window,
                NameAr = "مثلث قائمة منسدلة — أسفل", NameEn = "Dropdown Triangle (Down)",
                SourceProject = "KeyStatus",
                PathData = "M 0 0 L 4 4 L 8 0 Z"
            },
            new() {
                Id = "Icon_ComboArrow_Up", Category = IconCategory.Window,
                NameAr = "مثلث قائمة — أعلى", NameEn = "Triangle Up (Fill)",
                SourceProject = "Lumora",
                PathData = "M 0 4 L 4 0 L 8 4 Z"
            },
            new() {
                Id = "Icon_SortArrow", Category = IconCategory.Window,
                NameAr = "سهم فرز الجدول", NameEn = "DataGrid Sort Arrow",
                SourceProject = "Lumora",
                PathData = "M 0,4 L 3.5,0 L 7,4 Z"
            },
            new() {
                Id = "Icon_SubmenuArrow", Category = IconCategory.Window,
                NameAr = "سهم قائمة فرعية — يمين", NameEn = "Submenu Arrow (Right)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M 0 0 L 4 4 L 0 8 Z"
            },
            new() {
                Id = "Icon_SubmenuArrow_Left", Category = IconCategory.Window,
                NameAr = "سهم قائمة فرعية — يسار", NameEn = "Submenu Arrow (Left)",
                SourceProject = "Lumora",
                PathData = "M 4 0 L 0 4 L 4 8 Z"
            },
            new() {
                Id = "Icon_ToolTipArrow", Category = IconCategory.Window,
                NameAr = "سهم بطاقة التلميح", NameEn = "ToolTip Pointer Arrow",
                SourceProject = "XLUnlocker",
                PathData = "M 6,0 L 0,6 L 6,12",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_SwapRows", Category = IconCategory.Window,
                NameAr = "أسهم التبديل العمودية", NameEn = "Swap Vertical Arrows",
                SourceProject = "Lumora",
                PathData = "M16,17.01V10H14V17.01H11L15,21L19,17.01H16M9,3L5,6.99H8V14H10V6.99H13L9,3Z"
            },
            new() {
                Id = "Icon_ResizeGrip", Category = IconCategory.Window,
                NameAr = "مقبض التحجيم الزاوي (LTR)", NameEn = "Corner Resize Grip (LTR)",
                SourceProject = "KeyStatus",
                PathData = "M 16,16 L 16,8 L 8,16 Z M 16,4 L 4,16 L 0,16 L 16,0 Z"
            },
            new() {
                Id = "Icon_ResizeGrip_Rtl", Category = IconCategory.Window,
                NameAr = "مقبض التحجيم الزاوي (RTL)", NameEn = "Corner Resize Grip (RTL)",
                SourceProject = "Lumora",
                PathData = "M 0,16 L 0,8 L 8,16 Z M 0,4 L 12,16 L 16,16 L 0,0 Z"
            },

            // =========================================================================
            // 3. ACTIONS, FILES & CLIPBOARD
            // =========================================================================
            new() {
                Id = "Icon_Copy", Category = IconCategory.Actions,
                NameAr = "نسخ (ورقتان منحنيتان)", NameEn = "Copy (Rounded)",
                SourceProject = "Lumora",
                PathData = "M19,21H8V7H19M19,5H8A2,2 0 0,0 6,7V21A2,2 0 0,0 8,23H19A2,2 0 0,0 21,21V7A2,2 0 0,0 19,5M16,1H4A2,2 0 0,0 2,3V17H4V3H16V1Z"
            },
            new() {
                Id = "Icon_Copy_Alt", Category = IconCategory.Actions,
                NameAr = "نسخ (نسخة بديلة)", NameEn = "Copy (Alternate)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M16 1H4c-1.1 0-2 .9-2 2v14h2V3h12V1zm3 4H8c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h11c1.1 0 2-.9 2-2V7c0-1.1-.9-2-2-2zm0 16H8V7h11v14z"
            },
            new() {
                Id = "Icon_Cut", Category = IconCategory.Actions,
                NameAr = "قص — مقص (يمين)", NameEn = "Cut Scissors (Right)",
                SourceProject = "XLUnlocker",
                PathData = "M9.64 7.64c.23-.5.36-1.05.36-1.64 0-2.21-1.79-4-4-4S2 3.79 2 6s1.79 4 4 4c.59 0 1.14-.13 1.64-.36L10 12l-2.36 2.36C7.14 14.13 6.59 14 6 14c-2.21 0-4 1.79-4 4s1.79 4 4 4 4-1.79 4-4c0-.59-.13-1.14-.36-1.64L12 14l7 7h3v-1L9.64 7.64zM6 8c-1.1 0-2-.89-2-2s.9-2 2-2 2 .89 2 2-.9 2-2 2zm0 12c-1.1 0-2-.89-2-2s.9-2 2-2 2 .89 2 2-.9 2-2 2zm6-7.5c-.28 0-.5-.22-.5-.5s.22-.5.5-.5.5.22.5.5-.22.5-.5.5zM19 3l-6 6 2 2 7-7V3z"
            },
            new() {
                Id = "Icon_Cut_Up", Category = IconCategory.Actions,
                NameAr = "قص — مقص (عمودي للأعلى)", NameEn = "Cut Scissors (Vertical Up)",
                SourceProject = "Lumora",
                PathData = "M7.64,14.36 C7.14,14.13 6.59,14 6,14 C3.79,14 2,15.79 2,18 C2,20.21 3.79,22 6,22 C8.21,22 10,20.21 10,18 C10,17.41 9.87,16.86 9.64,16.36 L12,14 L14.36,16.36 C14.13,16.86 14,17.41 14,18 C14,20.21 15.79,22 18,22 C20.21,22 22,20.21 22,18 C22,15.79 20.21,14 18,14 C17.41,14 16.86,14.13 16.36,14.36 L14,12 L21,5 V2 H20 L12,10 L4,2 H3 V5 L10,12 L7.64,14.36 Z M6,20 C4.9,20 4,19.1 4,18 C4,16.9 4.9,16 6,16 C7.1,16 8,16.9 8,18 C8,19.1 7.1,20 6,20 Z M18,20 C16.9,20 16,19.1 16,18 C16,16.9 16.9,16 18,16 C19.1,16 20,16.9 20,18 C20,19.1 19.1,20 18,20 Z"
            },
            new() {
                Id = "Icon_Cut_Left", Category = IconCategory.Actions,
                NameAr = "قص — مقص (معكوس لليسار)", NameEn = "Cut Scissors (Left)",
                SourceProject = "Lumora",
                PathData = "M14.36,7.64 C14.13,7.14 14,6.59 14,6 C14,3.79 15.79,2 18,2 C20.21,2 22,3.79 22,6 C22,8.21 20.21,10 18,10 C17.41,10 16.86,9.87 16.36,9.64 L14,12 L16.36,14.36 C16.86,14.13 17.41,14 18,14 C20.21,14 22,15.79 22,18 C22,20.21 20.21,22 18,22 C15.79,22 14,20.21 14,18 C14,17.41 14.13,16.86 14.36,16.36 L12,14 L5,21 H2 V20 L14.36,7.64 Z M18,8 C19.1,8 20,7.11 20,6 C20,4.89 19.1,4 18,4 C16.89,4 16,4.89 16,6 C16,7.11 16.89,8 18,8 Z M18,20 C19.1,20 20,19.11 20,18 C20,16.89 19.1,16 18,16 C16.89,16 16,16.89 16,18 C16,19.11 16.89,20 18,20 Z M5,3 L11,9 L9,11 L2,4 V3 Z"
            },
            new() {
                Id = "Icon_Paste", Category = IconCategory.Actions,
                NameAr = "لصق (حافظة)", NameEn = "Paste (Clipboard)",
                SourceProject = "XLUnlocker",
                PathData = "M19,20H5V4H7V7H17V4H19M12,2A1,1 0 0,1 13,3A1,1 0 0,1 12,4A1,1 0 0,1 11,3A1,1 0 0,1 12,2M19,2H14.82C14.4,0.84 13.3,0 12,0C10.7,0 9.6,0.84 9.18,2H5A2,2 0 0,0 3,4V20A2,2 0 0,0 5,22H19A2,2 0 0,0 21,20V4A2,2 0 0,0 19,2Z"
            },
            new() {
                Id = "Icon_SelectAll", Category = IconCategory.Actions,
                NameAr = "تحديد الكل", NameEn = "Select All",
                SourceProject = "XLUnlocker",
                PathData = "M 2,1 H 16 A 1,1 0 0 1 17,2 V 16 A 1,1 0 0 1 16,17 H 2 A 1,1 0 0 1 1,16 V 2 A 1,1 0 0 1 2,1 Z M 6,5 H 12 A 1,1 0 0 1 13,6 V 12 A 1,1 0 0 1 12,13 H 6 A 1,1 0 0 1 5,12 V 6 A 1,1 0 0 1 6,5 Z",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_Delete", Category = IconCategory.Actions,
                NameAr = "حذف (سلة مهملات)", NameEn = "Delete (Trash)",
                SourceProject = "XLUnlocker",
                PathData = "M9,3V4H4V6H5V19A2,2 0 0,0 7,21H17A2,2 0 0,0 19,19V6H20V4H15V3H9M7,6H17V19H7V6M9,8V17H11V8H9M13,8V17H15V8H13Z"
            },
            new() {
                Id = "Icon_Save", Category = IconCategory.Actions,
                NameAr = "حفظ (قرص)", NameEn = "Save",
                SourceProject = "Lumora",
                PathData = "M15,9H5V5H15M12,19A3,3 0 0,1 9,16A3,3 0 0,1 12,13A3,3 0 0,1 15,16A3,3 0 0,1 12,19M17,3H5C3.89,3 3,3.9 3,5V19A2,2 0 0,0 5,21H19A2,2 0 0,0 21,19V7L17,3Z"
            },
            new() {
                Id = "Icon_Save_OutlineCorner", Category = IconCategory.Actions,
                NameAr = "حفظ (حافة مائلة)", NameEn = "Save (Chamfer Corner)",
                SourceProject = "XLUnlocker",
                PathData = "M16.17,3H5C3.89,3 3,3.89 3,5V19C3,20.1 3.89,21 5,21H19C20.1,21 21,20.1 21,19V7.83C21,7.3 20.79,6.79 20.41,6.41L17.59,3.59C17.21,3.21 16.7,3 16.17,3ZM14,8C14,8.55 13.55,9 13,9H7C6.45,9 6,8.55 6,8V6C6,5.45 6.45,5 7,5H13C13.55,5 14,5.45 14,6ZM12,19A3,3 0 0,1 9,16A3,3 0 0,1 12,13A3,3 0 0,1 15,16A3,3 0 0,1 12,19Z"
            },
            new() {
                Id = "Icon_Export", Category = IconCategory.Actions,
                NameAr = "تصدير ملف / بيانات", NameEn = "Export File",
                SourceProject = "Lumora",
                PathData = "M14,2H6A2,2 0 0,0 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2M18,20H6V4H13V9H18V20M12,19L16,15H13.5V12H10.5V15H8L12,19Z"
            },
            new() {
                Id = "Icon_Refresh_Dual", Category = IconCategory.Actions,
                NameAr = "تحديث (سهمان متقابلان)", NameEn = "Refresh (Dual Arrows)",
                SourceProject = "XLUnlocker",
                PathData = "M12,18A6,6 0 0,1 6,12C6,11 6.25,10.03 6.7,9.2L5.24,7.74C4.46,8.97 4,10.43 4,12A8,8 0 0,0 12,20V23L16,19L12,15M12,4V1L8,5L12,9V6A6,6 0 0,1 18,12C18,13 17.75,13.97 17.3,14.8L18.76,16.26C19.54,15.03 20,13.57 20,12A8,8 0 0,0 12,4Z"
            },
            new() {
                Id = "Icon_Refresh_Single", Category = IconCategory.Actions,
                NameAr = "تحديث (سهم مفرد)", NameEn = "Refresh (Single Arrow)",
                SourceProject = "XLUnlocker",
                PathData = "M17.65 6.35C16.2 4.9 14.21 4 12 4c-4.42 0-7.99 3.58-7.99 8s3.57 8 7.99 8c3.73 0 6.84-2.55 7.73-6h-2.08c-.82 2.33-3.04 4-5.65 4-3.31 0-6-2.69-6-6s2.69-6 6-6c1.66 0 3.14.69 4.22 1.78L13 11h7V4l-2.35 2.35z"
            },
            new() {
                Id = "Icon_Reset", Category = IconCategory.Actions,
                NameAr = "إعادة تعيين", NameEn = "Reset / Undo",
                SourceProject = "Lumora",
                PathData = "M12,5V1L7,6L12,11V7A6,6 0 0,1 18,13A6,6 0 0,1 12,19A6,6 0 0,1 6,13H4A8,8 0 0,0 12,21A8,8 0 0,0 20,13A8,8 0 0,0 12,5Z"
            },
            new() {
                Id = "Icon_ClearList", Category = IconCategory.Actions,
                NameAr = "مسح القائمة", NameEn = "Clear List",
                SourceProject = "XLUnlocker",
                PathData = "M14 10H2V12H14V10M14 6H2V8H14V6M2 16H10V14H2V16M21.5 11.5L23 13L20 16L23 19L21.5 20.5L18.5 17.5L15.5 20.5L14 19L17 16L14 13L15.5 11.5L18.5 14.5L21.5 11.5Z"
            },
            new() {
                Id = "Icon_Play", Category = IconCategory.Actions,
                NameAr = "تشغيل / بدء العملية", NameEn = "Play / Start",
                SourceProject = "XLUnlocker",
                PathData = "M8,6.82V17.18C8,17.97 8.87,18.45 9.54,18L17.68,12.82C18.26,12.45 18.26,11.55 17.68,11.18L9.54,6C8.87,5.55 8,6.03 8,6.82Z"
            },
            new() {
                Id = "Icon_Stop", Category = IconCategory.Actions,
                NameAr = "إيقاف (مربع ناعم)", NameEn = "Stop (Rounded Square)",
                SourceProject = "XLUnlocker",
                PathData = "M 6 4 L 18 4 C 19.1 4 20 4.9 20 6 L 20 18 C 20 19.1 19.1 20 18 20 L 6 20 C 4.9 20 4 19.1 4 18 L 4 6 C 4 4.9 4.9 4 6 4 Z"
            },
            new() {
                Id = "Icon_File", Category = IconCategory.Actions,
                NameAr = "ملف / مستند", NameEn = "File Document",
                SourceProject = "XLUnlocker",
                PathData = "M14,2H6A2,2 0 0,0 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2M18,20H6V4H13V9H18V20Z"
            },
            new() {
                Id = "Icon_Folder", Category = IconCategory.Actions,
                NameAr = "مجلد مغلق", NameEn = "Folder",
                SourceProject = "XLUnlocker",
                PathData = "M10,4H4C2.89,4 2,4.89 2,6V18A2,2 0 0,0 4,20H20A2,2 0 0,0 22,18V8C22,6.89 21.1,6 20,6H12L10,4Z"
            },
            new() {
                Id = "Icon_Folder_Open", Category = IconCategory.Actions,
                NameAr = "مجلد مفتوح", NameEn = "Folder Open",
                SourceProject = "XLUnlocker",
                PathData = "M19,20H4C2.89,20 2,19.1 2,18V6C2,4.89 2.89,4 4,4H10L12,6H19A2,2 0 0,1 21,8H21L4,8V18L6.14,10.7C6.4,9.8 7.31,9 8.28,9H22A2,2 0 0,1 24,11V18C24,19.1 23.1,20 22,20H19Z"
            },
            new() {
                Id = "Icon_Subfolder_Composite", Category = IconCategory.Actions,
                NameAr = "تفرع المجلدات (مركّب كامل)", NameEn = "Search Subfolders (Composite)",
                SourceProject = "XLUnlocker",
                IsComposite = true,
                PathData = "M 4,14 A 7,7 0 0 0 10,20",
                CompositePreviewBuilder = BuildSubfolderCompositePreview,
                CompositeXaml =
@"<Viewbox Width=""24"" Height=""24"" FlowDirection=""LeftToRight"">
    <Canvas Width=""24"" Height=""24"">
        <Path Data=""M 4,14 A 7,7 0 0 0 10,20"" Stroke=""{DynamicResource TextSecondary}"" StrokeThickness=""2.5"" StrokeEndLineCap=""Round"" StrokeStartLineCap=""Round"" Fill=""Transparent""/>
        <Path Data=""M11,4.66 L12.8,7.066 C13.12,7.493 13.626,7.75 14.16,7.75 H19.5 C20.88,7.75 22,8.869 22,10.25 V17.5 C22,18.88 20.88,20 19.5,20 H4.5 C3.12,20 2,18.88 2,17.5 V6.5 C2,5.119 3.12,4 4.5,4 H10 Q10.5,4 11,4.66 Z"" Fill=""{DynamicResource TextSecondary}"">
            <Path.RenderTransform>
                <TransformGroup>
                    <ScaleTransform ScaleX=""0.55"" ScaleY=""0.55""/>
                    <TranslateTransform X=""1"" Y=""1""/>
                </TransformGroup>
            </Path.RenderTransform>
        </Path>
        <Path Data=""M11,4.66 L12.8,7.066 C13.12,7.493 13.626,7.75 14.16,7.75 H19.5 C20.88,7.75 22,8.869 22,10.25 V17.5 C22,18.88 20.88,20 19.5,20 H4.5 C3.12,20 2,18.88 2,17.5 V6.5 C2,5.119 3.12,4 4.5,4 H10 Q10.5,4 11,4.66 Z"" Fill=""Transparent"" Stroke=""{DynamicResource WindowBackground}"" StrokeThickness=""4"" StrokeLineJoin=""Round"">
            <Path.RenderTransform>
                <TransformGroup>
                    <ScaleTransform ScaleX=""0.55"" ScaleY=""0.55""/>
                    <TranslateTransform X=""9"" Y=""9""/>
                </TransformGroup>
            </Path.RenderTransform>
        </Path>
        <Path Data=""M11,4.66 L12.8,7.066 C13.12,7.493 13.626,7.75 14.16,7.75 H19.5 C20.88,7.75 22,8.869 22,10.25 V17.5 C22,18.88 20.88,20 19.5,20 H4.5 C3.12,20 2,18.88 2,17.5 V6.5 C2,5.119 3.12,4 4.5,4 H10 Q10.5,4 11,4.66 Z"" Fill=""{DynamicResource TextSecondary}"" Stroke=""{DynamicResource TextSecondary}"" StrokeThickness=""1.5"" StrokeLineJoin=""Round"">
            <Path.RenderTransform>
                <TransformGroup>
                    <ScaleTransform ScaleX=""0.55"" ScaleY=""0.55""/>
                    <TranslateTransform X=""9"" Y=""9""/>
                </TransformGroup>
            </Path.RenderTransform>
        </Path>
    </Canvas>
</Viewbox>"
            },
            new() {
                Id = "Icon_Subfolder_Arc", Category = IconCategory.Actions,
                NameAr = "تفرع المجلدات (القوس فقط)", NameEn = "Subfolder Branch Arc",
                SourceProject = "XLUnlocker",
                PathData = "M 4,14 A 7,7 0 0 0 10,20",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_License", Category = IconCategory.Actions,
                NameAr = "مستند الترخيص والشهادة", NameEn = "License Certificate",
                SourceProject = "Lumora",
                PathData = "M14,2H6A2,2 0 0,0 4,4V20A2,2 0 0,0 6,22H18A2,2 0 0,0 20,20V8L14,2M18,20H6V4H13V9H18V20M10,19L12,17.5L14,19V14.5A2.5,2.5 0 0,0 12,12A2.5,2.5 0 0,0 10,14.5V19Z"
            },
            new() {
                Id = "Icon_AddPlus", Category = IconCategory.Actions,
                NameAr = "إضافة (+) ناعم", NameEn = "Add Plus (Rounded)",
                SourceProject = "KeyStatus",
                PathData = "M 10,5.5 A 2,2 0 0,1 14,5.5 V 10 H 18.5 A 2,2 0 0,1 18.5,14 H 14 V 18.5 A 2,2 0 0,1 10,18.5 V 14 H 5.5 A 2,2 0 0,1 5.5,10 H 10 Z"
            },
            new() {
                Id = "Icon_Key_Diagonal", Category = IconCategory.Actions,
                NameAr = "مفتاح التفعيل (مائل خطي)", NameEn = "Activation Key (Diagonal)",
                SourceProject = "XLUnlocker",
                PathData = "M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Icon_Key_Horizontal", Category = IconCategory.Actions,
                NameAr = "مفتاح التفعيل (أفقي خطي)", NameEn = "Activation Key (Horizontal)",
                SourceProject = "KeyStatus",
                PathData = "M 8,8 A 3,3 0 1 0 2,8 A 3,3 0 1 0 8,8 M 8,8 H 14 M 11,8 V 11 M 13,8 V 10",
                IsStroke = true, StrokeWidth = 1.7
            },
            new() {
                Id = "Icon_Key_ModernFilled", Category = IconCategory.Actions,
                NameAr = "مفتاح تفعيل عصري (ممتلئ)", NameEn = "Modern Key (Solid)",
                SourceProject = "Lumora",
                PathData = "M12.65,10C11.83,7.67 9.61,6 7,6A6,6 0 0,0 1,12A6,6 0 0,0 7,18C9.61,18 11.83,16.33 12.65,14H17V18H21V14H23V10H12.65M7,14A2,2 0 0,1 5,12A2,2 0 0,1 7,10A2,2 0 0,1 9,12A2,2 0 0,1 7,14Z"
            },
            new() {
                Id = "Icon_Key_ShieldLock", Category = IconCategory.Actions,
                NameAr = "مفتاح ترخيص داخل درع أمان", NameEn = "Shield License Keyhole",
                SourceProject = "Lumora",
                PathData = "M12,1L3,5V11C3,16.55 6.84,21.74 12,23C17.16,21.74 21,16.55 21,11V5L12,1M12,7A2,2 0 0,1 14,9C14,9.74 13.6,10.39 13,10.73V14H11V10.73C10.4,10.39 10,9.74 10,9A2,2 0 0,1 12,7Z"
            },

            // =========================================================================
            // 4. STATUS, DIALOGS, THEMES & HARDWARE
            // =========================================================================
            new() {
                Id = "Icon_Check", Category = IconCategory.Status,
                NameAr = "صح (ممتلئ)", NameEn = "Checkmark (Filled)",
                SourceProject = "Lumora",
                PathData = "M21,7L9,19L3.5,13.5L4.91,12.09L9,16.17L19.59,5.59L21,7Z"
            },
            new() {
                Id = "Icon_Check_XL", Category = IconCategory.Status,
                NameAr = "صح (ممتلئ حاد)", NameEn = "Checkmark (Sharp Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z"
            },
            new() {
                Id = "Icon_Check_CheckBox", Category = IconCategory.Status,
                NameAr = "صح (خطي — مربع اختيار)", NameEn = "Checkmark (Stroke — CheckBox)",
                SourceProject = "XLUnlocker",
                PathData = "M0,4 L4,8 L10,0",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_Check_Menu", Category = IconCategory.Status,
                NameAr = "صح (خطي — قائمة)", NameEn = "Checkmark (Stroke — Menu)",
                SourceProject = "KeyStatus",
                PathData = "M 2 8 L 6 12 L 14 4",
                IsStroke = true, StrokeWidth = 2.0
            },
            new() {
                Id = "Icon_Check_Report", Category = IconCategory.Status,
                NameAr = "صح (خطي — تقارير)", NameEn = "Checkmark (Stroke — Report)",
                SourceProject = "Lumora",
                PathData = "M 1,5.5 L 4,8.5 L 9.5,2",
                IsStroke = true, StrokeWidth = 1.8
            },
            new() {
                Id = "Icon_CheckCircle_Outline", Category = IconCategory.Status,
                NameAr = "تم بنجاح (دائرة مفرغة)", NameEn = "Success Circle (Outlined)",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M12,2A10,10 0 0,1 22,12A10,10 0 0,1 12,22A10,10 0 0,1 2,12A10,10 0 0,1 12,2M12,4A8,8 0 0,0 4,12A8,8 0 0,0 12,20A8,8 0 0,0 20,12A8,8 0 0,0 12,4M11,16.5L6.5,12L7.91,10.59L11,13.67L16.59,8.09L18,9.5L11,16.5Z"
            },
            new() {
                Id = "Icon_CheckCircle_Solid", Category = IconCategory.Status,
                NameAr = "تم بنجاح (دائرة ممتلئة)", NameEn = "Success Circle (Solid)",
                SourceProject = "XLUnlocker",
                PathData = "M 12 2C 6.48 2 2 6.48 2 12C 2 17.52 6.48 22 12 22C 17.52 22 22 17.52 22 12C 22 6.48 17.52 2 12 2 Z M 10 17L 5 12L 6.41 10.59L 10 14.17L 17.59 6.58L 19 8L 10 17 Z"
            },
            new() {
                Id = "Icon_Cross", Category = IconCategory.Status,
                NameAr = "خطأ / غير مدعوم (✕ ممتلئ)", NameEn = "Cross Mark (Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M19 6.41L17.59 5 12 10.59 6.41 5 5 6.41 10.59 12 5 17.59 6.41 19 12 13.41 17.59 19 19 17.59 13.41 12z"
            },
            new() {
                Id = "Icon_ErrorCircle", Category = IconCategory.Status,
                NameAr = "تنبيه خطأ (دائرة !)", NameEn = "Error Circle",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M12,2C6.48,2 2,6.48 2,12C2,17.52 6.48,22 12,22C17.52,22 22,17.52 22,12C22,6.48 17.52,2 12,2M13,17H11V15H13V17M13,13H11V7H13V13Z"
            },
            new() {
                Id = "Icon_WarningTriangle", Category = IconCategory.Status,
                NameAr = "مثلث تحذير", NameEn = "Warning Triangle",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M12,2L1,21H23M12,6L19.53,19H4.47M11,10V14H13V10M11,16V18H13V16"
            },
            new() {
                Id = "Icon_QuestionCircle", Category = IconCategory.Status,
                NameAr = "استفهام داخل دائرة", NameEn = "Question Circle",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M11,18H13V16H11V18M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,20C7.59,20 4,16.41 4,12C4,7.59 7.59,4 12,4C16.41,4 20,7.59 20,12C20,16.41 16.41,20 12,20M12,6A4,4 0 0,0 8,10H10A2,2 0 0,1 12,8A2,2 0 0,1 14,10C14,12 11,11.75 11,15H13C13,12.75 16,12.5 16,10A4,4 0 0,0 12,6Z"
            },
            new() {
                Id = "Icon_Report", Category = IconCategory.Status,
                NameAr = "تقرير العمليات", NameEn = "Operations Report",
                SourceProject = "Lumora",
                PathData = "M19,3H14.82C14.4,1.84 13.3,1 12,1C10.7,1 9.6,1.84 9.18,3H5A2,2 0 0,0 3,5V19A2,2 0 0,0 5,21H19A2,2 0 0,0 21,19V5A2,2 0 0,0 19,3M12,3A1,1 0 0,1 13,4A1,1 0 0,1 12,5A1,1 0 0,1 11,4A1,1 0 0,1 12,3M10,17L6,13L7.41,11.59L10,14.17L16.59,7.58L18,9L10,17Z"
            },
            new() {
                Id = "Icon_LastReport_Outline", Category = IconCategory.Status,
                NameAr = "آخر تقرير (شريط العنوان)", NameEn = "Last Report (TitleBar)",
                SourceProject = "XLUnlocker",
                PathData = "M 2,1 H 8 A 1,1 0 0 1 9,2 V 8 A 1,1 0 0 1 8,9 H 2 A 1,1 0 0 1 1,8 V 2 A 1,1 0 0 1 2,1 Z M 1,3.5 H 9 M 3,6 H 7 M 3,7.5 H 5.5",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Icon_Modal", Category = IconCategory.Status,
                NameAr = "بطاقة الحوار الداخلي (مركزية منحنية)", NameEn = "Modal Dialog Window (Centered Rounded)",
                SourceProject = "Lumora",
                PathData = "M5,4 H19 A2,2 0 0,1 21,6 V18 A2,2 0 0,1 19,20 H5 A2,2 0 0,1 3,18 V6 A2,2 0 0,1 5,4 Z M19,17 A1,1 0 0,1 18,18 H6 A1,1 0 0,1 5,17 V8 H19 Z M9.4,10.6 H14.6 A1.2,1.2 0 0,1 15.8,11.8 V14.2 A1.2,1.2 0 0,1 14.6,15.4 H9.4 A1.2,1.2 0 0,1 8.2,14.2 V11.8 A1.2,1.2 0 0,1 9.4,10.6 Z"
            },
            new() {
                Id = "Icon_Modal_Corner", Category = IconCategory.Status,
                NameAr = "بطاقة الحوار الداخلي (زاوية منحنية)", NameEn = "Modal Dialog Window (Corner Rounded)",
                SourceProject = "Lumora",
                PathData = "M5,4 H19 A2,2 0 0,1 21,6 V18 A2,2 0 0,1 19,20 H5 A2,2 0 0,1 3,18 V6 A2,2 0 0,1 5,4 Z M19,17 A1,1 0 0,1 18,18 H6 A1,1 0 0,1 5,17 V8 H19 Z M8.2,10.0 H13.4 A1.2,1.2 0 0,1 14.6,11.2 V13.6 A1.2,1.2 0 0,1 13.4,14.8 H8.2 A1.2,1.2 0 0,1 7.0,13.6 V11.2 A1.2,1.2 0 0,1 8.2,10.0 Z"
            },
            new() {
                Id = "Icon_MsgBox", Category = IconCategory.Status,
                NameAr = "فقاعة نافذة الرسائل", NameEn = "Message Bubble Dialog",
                SourceProject = "Lumora",
                PathData = "M20,2H4A2,2 0 0,0 2,4V22L6,18H20A2,2 0 0,0 22,16V4A2,2 0 0,0 20,2M20,16H5.17L4,17.17V4H20V16M7,9H17V11H7V9M7,12H14V14H7V12M7,6H17V8H7V6Z"
            },
            new() {
                Id = "Icon_Shield", Category = IconCategory.Status,
                NameAr = "درع الحماية / الأمان", NameEn = "Security Shield",
                SourceProject = "XLUnlocker",
                PathData = "M 5 0 L 0 2 L 0 6 C 0 9 2.5 11 5 12 C 7.5 11 10 9 10 6 L 10 2 Z",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_ProCrown", Category = IconCategory.Status,
                NameAr = "تاج النسخة الاحترافية (PRO)", NameEn = "Pro Edition Crown",
                SourceProject = "KeyStatus",
                PathData = "M4.96,16.88 L3.70,9.78 A1.72,1.72 0 1,1 5.66,8.43 L8.13,9.91 L10.70,6.07 A1.72,1.72 0 1,1 13.30,6.07 L15.87,9.91 L18.34,8.43 A1.72,1.72 0 1,1 20.30,9.78 L19.04,16.88 Z M6.44,15.12 L17.56,15.12 L18.39,10.45 L15.33,12.29 L12.00,7.29 L8.67,12.29 L5.61,10.45 Z M4.96,18.60 H19.04 V20.40 H4.96 Z"
            },
            new() {
                Id = "Icon_PremiumGem", Category = IconCategory.Status,
                NameAr = "جوهرة النسخة المميزة (Premium)", NameEn = "Premium Edition Gem",
                SourceProject = "Lumora",
                PathData = "M5.31,4.71 Q6.20,3.50 7.70,3.50 L16.30,3.50 Q17.80,3.50 18.69,4.71 L21.05,7.91 Q22.00,9.20 20.96,10.41 L13.18,19.44 Q12.00,20.80 10.82,19.44 L3.04,10.41 Q2.00,9.20 2.95,7.91 Z M4.80,8.35 L7.16,8.35 L8.03,5.25 L7.08,5.25 Z M8.92,8.35 L15.08,8.35 L14.21,5.25 L9.79,5.25 Z M16.84,8.35 L19.20,8.35 L16.92,5.25 L15.97,5.25 Z M8.77,14.37 L7.20,10.05 L5.04,10.05 Z M12.00,18.30 L14.99,10.05 L9.01,10.05 Z M15.23,14.37 L18.96,10.05 L16.80,10.05 Z"
            },
            new() {
                Id = "Icon_Bell", Category = IconCategory.Status,
                NameAr = "جرس التنبيه", NameEn = "Notification Bell",
                SourceProject = "Lumora",
                PathData = "M21,19V20H3V19L5,17V11C5,7.9 7.03,5.17 10,4.29C10,4.19 10,4.1 10,4A2,2 0 0,1 12,2A2,2 0 0,1 14,4C14,4.1 14,4.19 14,4.29C16.97,5.17 19,7.9 19,11V17L21,19M14,21A2,2 0 0,1 12,23A2,2 0 0,1 10,21"
            },
            new() {
                Id = "Icon_AutoStartup", Category = IconCategory.Status,
                NameAr = "إقلاع تلقائي (بدء التشغيل مع النظام)", NameEn = "Auto-Startup (Launch with OS)",
                SourceProject = "Lumora",
                PathData = "M4.3,2.5 H9.2 A1.8,1.8 0 0,1 11,4.3 V9.2 A1.8,1.8 0 0,1 9.2,11 H4.3 A1.8,1.8 0 0,1 2.5,9.2 V4.3 A1.8,1.8 0 0,1 4.3,2.5 Z M14.8,2.5 H19.7 A1.8,1.8 0 0,1 21.5,4.3 V9.2 A1.8,1.8 0 0,1 19.7,11 H14.8 A1.8,1.8 0 0,1 13,9.2 V4.3 A1.8,1.8 0 0,1 14.8,2.5 Z M4.3,13 H9.2 A1.8,1.8 0 0,1 11,14.8 V19.7 A1.8,1.8 0 0,1 9.2,21.5 H4.3 A1.8,1.8 0 0,1 2.5,19.7 V14.8 A1.8,1.8 0 0,1 4.3,13 Z M13.5,13.6 Q13.5,12.7 14.3,13.2 L20.9,16.7 Q21.7,17.25 20.9,17.8 L14.3,21.3 Q13.5,21.8 13.5,20.9 Z"
            },
            new() {
                Id = "Icon_Rocket", Category = IconCategory.Status,
                NameAr = "انطلاق الإقلاع العصري", NameEn = "Modern Startup Launch",
                SourceProject = "Lumora",
                PathData = "M21.2,2.8 Q21.6,3.2 21.3,4.0 L15.1,20.4 Q14.6,21.6 13.7,20.5 L10.6,15.8 L16.9,7.1 L8.2,13.4 L3.5,10.3 Q2.4,9.4 3.6,8.9 L20.0,2.7 Q20.8,2.4 21.2,2.8 Z M8.5,17.2 L6.8,18.9 A1.0,1.0 0 0,1 5.4,17.5 L7.1,15.8 A1.0,1.0 0 0,1 8.5,17.2 Z"
            },
            new() {
                Id = "Icon_Spinner", Category = IconCategory.Status,
                NameAr = "قوس التحميل الدائري", NameEn = "Loading Spinner Arc",
                SourceProject = "XLUnlocker • KeyStatus",
                PathData = "M20,2 A18,18 0 1,1 2,20",
                IsStroke = true, StrokeWidth = 2.6
            },
            new() {
                Id = "Icon_EyeSlash", Category = IconCategory.Status,
                NameAr = "إخفاء العنصر", NameEn = "Hide / Eye Slash",
                SourceProject = "KeyStatus",
                PathData = "M 1 8 C 4 3 12 3 15 8 C 12 13 4 13 1 8 M 8 5 A 3 3 0 1 0 8 11 A 3 3 0 1 0 8 5 M 3 3 L 13 13",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_BulletDot", Category = IconCategory.Status,
                NameAr = "نقطة حالة التقرير", NameEn = "Report Bullet Dot",
                SourceProject = "XLUnlocker",
                PathData = "M 10 2 A 8 8 0 1 0 10 18 A 8 8 0 1 0 10 2"
            },
            new() {
                Id = "Icon_Monitor_Filled", Category = IconCategory.Status,
                NameAr = "شاشة / النظام (ممتلئ بإطار)", NameEn = "Monitor / System (Solid Frame)",
                SourceProject = "KeyStatus",
                PathData = "M21,16H3V4H21M21,2H3C1.89,2 1,2.89 1,4V16A2,2 0 0,0 3,18H10V20H8V22H16V20H14V18H21A2,2 0 0,0 23,16V4C23,2.89 22.1,2 21,2Z"
            },
            new() {
                Id = "Icon_Monitor_Alt", Category = IconCategory.Status,
                NameAr = "شاشة / النظام (إطار رفيع)", NameEn = "Monitor / System (Thin)",
                SourceProject = "XLUnlocker",
                PathData = "M21 3H3c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h5v2h8v-2h5c1.1 0 1.99-.9 1.99-2L23 5c0-1.1-.9-2-2-2zm0 14H3V5h18v12z"
            },
            new() {
                Id = "Icon_Theme", Category = IconCategory.Status,
                NameAr = "أيقونة الثيم (نصف ممتلئ)", NameEn = "Theme Contrast Circle",
                SourceProject = "XLUnlocker",
                PathData = "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,4A8,8 0 0,1 20,12A8,8 0 0,1 12,20V4Z"
            },
            new() {
                Id = "Icon_Sun_Filled", Category = IconCategory.Status,
                NameAr = "الشمس — ثيم فاتح (ممتلئ)", NameEn = "Sun Light (Filled)",
                SourceProject = "KeyStatus",
                PathData = "M12,7A5,5 0 0,1 17,12A5,5 0 0,1 12,17A5,5 0 0,1 7,12A5,5 0 0,1 12,7M12,9A3,3 0 0,0 9,12A3,3 0 0,0 12,15A3,3 0 0,0 15,12A3,3 0 0,0 12,9M12,2L14.39,5.42C13.65,5.15 12.84,5 12,5C11.16,5 10.35,5.15 9.61,5.42L12,2M3.34,7L7.5,6.65C6.9,7.16 6.36,7.78 5.94,8.5C5.5,9.24 5.25,10 5.11,10.79L3.34,7M3.36,17L5.12,13.23C5.26,14 5.53,14.78 5.95,15.5C6.37,16.24 6.91,16.86 7.5,17.37L3.36,17M20.65,7L18.88,10.79C18.74,10 18.47,9.23 18.05,8.5C17.63,7.78 17.1,7.15 16.5,6.64L20.65,7M20.64,17L16.5,17.36C17.09,16.85 17.62,16.22 18.04,15.5C18.46,14.77 18.73,14 18.87,13.21L20.64,17M12,22L9.59,18.56C10.33,18.83 11.14,19 12,19C12.82,19 13.63,18.86 14.37,18.58L12,22Z"
            },
            new() {
                Id = "Icon_Sun_Outline", Category = IconCategory.Status,
                NameAr = "الشمس — ثيم فاتح (خطي)", NameEn = "Sun Light (Outline)",
                SourceProject = "XLUnlocker",
                PathData = "M12 16a4 4 0 1 0 0-8 4 4 0 0 0 0 8z M12 3v3 M12 18v3 M3 12h3 M18 12h3 M5.64 5.64l2.12 2.12 M16.24 16.24l2.12 2.12 M5.64 18.36l2.12-2.12 M16.24 7.76l2.12-2.12",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_Moon_Filled", Category = IconCategory.Status,
                NameAr = "الهلال — ثيم داكن (ممتلئ)", NameEn = "Moon Dark (Filled)",
                SourceProject = "Lumora",
                PathData = "M12,3A9,9 0 1,0 21,12C21,11.54 20.96,11.08 20.9,10.64A7,7 0 0,1 11.36,3.1C11.57,3.04 11.78,3 12,3Z"
            },
            new() {
                Id = "Icon_Moon_Stars", Category = IconCategory.Status,
                NameAr = "الهلال والنجوم (خطي)", NameEn = "Moon & Stars (Outline)",
                SourceProject = "KeyStatus",
                PathData = "M18.5,2.5 L19.2,4.3 L21,5 L19.2,5.7 L18.5,7.5 L17.8,5.7 L16,5 L17.8,4.3 Z M12.1,22 C6.58,22 2.1,17.52 2.1,12 C2.1,7.47 5.12,3.64 9.36,2.37 C9.94,2.2 10.5,2.68 10.39,3.27 C9.81,6.4 10.74,9.66 12.92,11.84 C15.1,14.02 18.36,14.95 21.49,14.37 C22.08,14.26 22.56,14.82 22.39,15.4 C21.12,19.64 17.29,22 12.1,22 Z",
                IsStroke = true, StrokeWidth = 1.4
            },
            new() {
                Id = "Icon_Moon_Outline", Category = IconCategory.Status,
                NameAr = "الهلال (خطي بسيط)", NameEn = "Moon Dark (Outline)",
                SourceProject = "XLUnlocker",
                PathData = "M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_Globe_Map", Category = IconCategory.Status,
                NameAr = "الكرة الأرضية — اللغة (خريطة)", NameEn = "Globe (Continents Map)",
                SourceProject = "Lumora",
                PathData = "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M11,19.93C7.05,19.44 4,16.08 4,12C4,11.38 4.08,10.79 4.21,10.21L9,15V16A2,2 0 0,0 11,18V19.93M17.9,17.39C17.64,16.58 16.9,16 16,16H15V13A1,1 0 0,0 14,12H8V10H10A1,1 0 0,0 11,9V7H13A2,2 0 0,0 15,5V4.59C17.93,5.78 20,8.65 20,12C20,14.08 19.2,15.97 17.9,17.39Z"
            },
            new() {
                Id = "Icon_Globe_FilledGrid", Category = IconCategory.Status,
                NameAr = "الكرة الأرضية (شبكة ممتلئة)", NameEn = "Globe (Filled Grid)",
                SourceProject = "KeyStatus",
                PathData = "M11.99 2C6.47 2 2 6.48 2 12s4.47 10 9.99 10C17.52 22 22 17.52 22 12S17.52 2 11.99 2zm6.93 6h-2.95c-.32-1.25-.78-2.45-1.38-3.56 1.84.63 3.37 1.91 4.33 3.56zM12 4.04c.83 1.2 1.48 2.53 1.91 3.96h-3.82c.43-1.43 1.08-2.76 1.91-3.96zM4.26 14C4.09 13.36 4 12.69 4 12s.09-1.36.26-2h3.38c-.08.66-.14 1.32-.14 2 0 .68.06 1.34.14 2H4.26zm.82 2h2.95c.32 1.25.78 2.45 1.38 3.56-1.84-.63-3.37-1.9-4.33-3.56zm2.95-8H5.08c.96-1.66 2.49-2.93 4.33-3.56C8.81 5.55 8.35 6.75 8.03 8zM12 19.96c-.83-1.2-1.48-2.53-1.91-3.96h3.82c-.43 1.43-1.08 2.76-1.91 3.96zM14.34 14H9.66c-.09-.66-.16-1.32-.16-2 0-.68.07-1.35.16-2h4.68c.09.65.16 1.32.16 2 0 .68-.07 1.34-.16 2zm.25 5.56c.6-1.11 1.06-2.31 1.38-3.56h2.95c-.96 1.65-2.49 2.93-4.33 3.56zM16.36 14c.08-.66.14-1.32.14-2 0-.68-.06-1.34-.14-2h3.38c.17.64.26 1.31.26 2s-.09 1.36-.26 2h-3.38z"
            },
            new() {
                Id = "Icon_Globe_WireCross", Category = IconCategory.Status,
                NameAr = "الويب (خطي متقاطع)", NameEn = "Website Globe (Crossed)",
                SourceProject = "XLUnlocker",
                PathData = "M12,2 A10,10 0 1,1 12,22 A10,10 0 1,1 12,2 Z M12,2 A4.5,10 0 0,0 12,22 A4.5,10 0 0,0 12,2 Z M12,2 V22 M2,12 H22 M3.34,7 H20.66 M3.34,17 H20.66",
                IsStroke = true, StrokeWidth = 1.5
            },
            new() {
                Id = "Icon_Globe_WireThin", Category = IconCategory.Status,
                NameAr = "الويب (خطي ناعم)", NameEn = "Website Globe (Thin)",
                SourceProject = "KeyStatus",
                PathData = "M 3 12 A 9 9 0 1 0 21 12 A 9 9 0 0 0 3 12 M 3.6 9 H 20.4 M 3.6 15 H 20.4 M 11.5 3 A 17 17 0 0 0 11.5 21 M 12.5 3 A 17 17 0 0 1 12.5 21",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_Translate", Category = IconCategory.Status,
                NameAr = "الترجمة واللغات", NameEn = "Translate",
                SourceProject = "XLUnlocker",
                PathData = "M12.87 15.07l-2.54-2.51.03-.03A17.52 17.52 0 0014.07 6H17V4h-7V2H8v2H1v2h11.17C11.5 7.92 10.44 9.75 9 11.35 8.07 10.32 7.3 9.19 6.69 8h-2c.73 1.63 1.73 3.17 2.98 4.56l-5.09 5.02L4 19l5-5 3.11 3.11.76-2.04zM18.5 10h-2L12 22h2l1.12-3h4.75L21 22h2l-4.5-12zm-2.62 7l1.62-4.33L19.12 17h-3.24z"
            },
            new() {
                Id = "Icon_Keyboard", Category = IconCategory.Status,
                NameAr = "لوحة المفاتيح والمؤشرات", NameEn = "Keyboard / Indicators",
                SourceProject = "KeyStatus",
                PathData = "M2,5 C1,5 0,6 0,7 L0,17 C0,18 1,19 2,19 L22,19 C23,19 24,18 24,17 L24,7 C24,6 23,5 22,5 Z M3,8 H6 V10 H3 Z M8,8 H11 V10 H8 Z M13,8 H16 V10 H13 Z M18,8 H21 V10 H18 Z M3,12 H6 V14 H3 Z M8,12 H21 V14 H8 Z"
            },
            new() {
                Id = "Icon_Keyboard_Square", Category = IconCategory.Status,
                NameAr = "لوحة المفاتيح والمؤشرات (مربع)", NameEn = "Keyboard / Indicators (Square)",
                SourceProject = "Lumora",
                PathData = "M4.6,4 H19.4 A2.6,2.6 0 0,1 22,6.6 V17.4 A2.6,2.6 0 0,1 19.4,20 H4.6 A2.6,2.6 0 0,1 2,17.4 V6.6 A2.6,2.6 0 0,1 4.6,4 Z M5.5,11.6 H7.1 A1.1,1.1 0 0,1 7.1,13.8 H5.5 A1.1,1.1 0 0,1 5.5,11.6 Z M11.3,11.6 H18.5 A1.1,1.1 0 0,1 18.5,13.8 H11.3 A1.1,1.1 0 0,1 11.3,11.6 Z M5.5,15.2 H12.7 A1.1,1.1 0 0,1 12.7,17.4 H5.5 A1.1,1.1 0 0,1 5.5,15.2 Z M16.9,15.2 H18.5 A1.1,1.1 0 0,1 18.5,17.4 H16.9 A1.1,1.1 0 0,1 16.9,15.2 Z"
            },
            new() {
                Id = "Icon_WinKey", Category = IconCategory.Status,
                NameAr = "شعار / مفتاح Windows", NameEn = "Windows Key",
                SourceProject = "KeyStatus",
                PathData = "M 3 5 L 6.5 4.5 L 6.5 7.5 L 3 7.5 Z M 7.5 4.3 L 13 3.5 L 13 7.5 L 7.5 7.5 Z M 3 8.5 L 6.5 8.5 L 6.5 11.5 L 3 11 Z M 7.5 8.5 L 13 8.5 L 13 12.5 L 7.5 11.7 Z"
            },
            new() {
                Id = "Icon_ShiftKey", Category = IconCategory.Status,
                NameAr = "مفتاح Shift", NameEn = "Shift Key Arrow",
                SourceProject = "KeyStatus",
                PathData = "M 8 2 L 14 8 L 10 8 L 10 14 L 6 14 L 6 8 L 2 8 Z"
            },
            new() {
                Id = "Icon_CtrlKey", Category = IconCategory.Status,
                NameAr = "مفتاح Ctrl", NameEn = "Ctrl Key Chevron",
                SourceProject = "KeyStatus",
                PathData = "M 3 11 L 8 5 L 13 11",
                IsStroke = true, StrokeWidth = 2.2
            },
            new() {
                Id = "Icon_AltKey", Category = IconCategory.Status,
                NameAr = "مفتاح Alt", NameEn = "Alt Key Symbol",
                SourceProject = "KeyStatus",
                PathData = "M 3 5 L 6 5 L 10 11 L 13 11 M 8.5 5 L 13 5",
                IsStroke = true, StrokeWidth = 1.9
            },
            new() {
                Id = "Icon_ScrollLock", Category = IconCategory.Status,
                NameAr = "مفتاح Scroll Lock", NameEn = "Scroll Lock Key",
                SourceProject = "KeyStatus",
                PathData = "M 11 4 L 13 4 L 13 14.5 L 16.3 11.2 L 17.7 12.6 L 12 18.3 L 6.3 12.6 L 7.7 11.2 L 11 14.5 Z M 6 20 L 18 20 L 18 22 L 6 22 Z"
            },
            new() {
                Id = "Icon_HddDrive_Composite", Category = IconCategory.Status,
                NameAr = "القرص الصلب ومؤشر LED (مركّب)", NameEn = "Hard Drive Activity (Composite)",
                SourceProject = "KeyStatus",
                IsComposite = true,
                PathData = "M 4 10 L 11 10",
                CompositePreviewBuilder = BuildHddCompositePreview,
                CompositeXaml =
@"<Canvas Width=""20"" Height=""20"">
    <Rectangle Stroke=""{DynamicResource TealColor}"" StrokeThickness=""1.5"" RadiusX=""1.5"" RadiusY=""1.5"" Width=""20"" Height=""12"" Canvas.Left=""0"" Canvas.Top=""4"" Fill=""Transparent""/>
    <Path Data=""M 4 10 L 11 10"" Stroke=""{DynamicResource CapsColor}"" StrokeThickness=""1.5"" StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round""/>
    <Ellipse Fill=""{DynamicResource CapsColor}"" Width=""2.5"" Height=""2.5"" Canvas.Left=""14.5"" Canvas.Top=""8.75""/>
</Canvas>"
            },
            new() {
                Id = "Icon_Speaker_Composite", Category = IconCategory.Status,
                NameAr = "السماعة وموجة الصوت (مركّب)", NameEn = "Audio Speaker (Composite)",
                SourceProject = "KeyStatus",
                IsComposite = true,
                PathData = "M 2 5.5 L 5 5.5 L 8.5 2.5 L 8.5 13.5 L 5 10.5 L 2 10.5 Z M 11.5 5.5 L 11.5 10.5",
                CompositePreviewBuilder = BuildSpeakerCompositePreview,
                CompositeXaml =
@"<Canvas Width=""16"" Height=""16"">
    <Path Data=""M 2 5.5 L 5 5.5 L 8.5 2.5 L 8.5 13.5 L 5 10.5 L 2 10.5 Z"" Fill=""{DynamicResource TealColor}""/>
    <Path Data=""M 11.5 5.5 L 11.5 10.5"" Stroke=""{DynamicResource TealColor}"" StrokeThickness=""1.5"" StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round""/>
</Canvas>"
            },

            // =========================================================================
            // 5. SOCIAL & DEVELOPER LINKS
            // =========================================================================
            new() {
                Id = "Icon_Email_Filled", Category = IconCategory.Social,
                NameAr = "البريد الإلكتروني (ممتلئ)", NameEn = "Email (Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M20,8L12,13L4,8V6L12,11L20,6M20,4H4C2.89,4 2,4.89 2,6V18A2,2 0 0,0 4,20H20A2,2 0 0,0 22,18V6C22,4.89 21.1,4 20,4Z"
            },
            new() {
                Id = "Icon_Email_Outline", Category = IconCategory.Social,
                NameAr = "البريد الإلكتروني (خطي)", NameEn = "Email (Outline)",
                SourceProject = "KeyStatus",
                PathData = "M 3 7 A 2 2 0 0 1 5 5 H 19 A 2 2 0 0 1 21 7 V 17 A 2 2 0 0 1 19 19 H 5 A 2 2 0 0 1 3 17 V 7 Z M 3 7 L 12 13 L 21 7",
                IsStroke = true, StrokeWidth = 1.7
            },
            new() {
                Id = "Icon_GitHub_Filled", Category = IconCategory.Social,
                NameAr = "GitHub (ممتلئ)", NameEn = "GitHub (Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M12,2A10,10 0 0,0 2,12C2,16.42 4.87,20.17 8.84,21.5C9.34,21.58 9.5,21.27 9.5,21C9.5,20.77 9.5,20.14 9.5,19.31C6.73,19.91 6.14,17.97 6.14,17.97C5.68,16.81 5.03,16.5 5.03,16.5C4.12,15.88 5.1,15.9 5.1,15.9C6.1,15.97 6.63,16.93 6.63,16.93C7.5,18.45 8.97,18 9.54,17.76C9.63,17.11 9.89,16.67 10.17,16.42C7.95,16.17 5.62,15.31 5.62,11.5C5.62,10.39 6,9.5 6.65,8.79C6.55,8.54 6.2,7.5 6.75,6.15C6.75,6.15 7.59,5.88 9.5,7.17C10.29,6.95 11.15,6.84 12,6.84C12.85,6.84 13.71,6.95 14.5,7.17C16.41,5.88 17.25,6.15 17.25,6.15C17.8,7.5 17.45,8.54 17.35,8.79C18,9.5 18.38,10.39 18.38,11.5C18.38,15.32 16.04,16.16 13.81,16.41C14.17,16.72 14.5,17.33 14.5,18.26C14.5,19.6 14.5,20.68 14.5,21C14.5,21.27 14.66,21.59 15.17,21.5C19.14,20.16 22,16.42 22,12A10,10 0 0,0 12,2Z"
            },
            new() {
                Id = "Icon_GitHub_Outline", Category = IconCategory.Social,
                NameAr = "GitHub (خطي)", NameEn = "GitHub (Outline)",
                SourceProject = "KeyStatus",
                PathData = "M 9 19 C 4.7 20.4 4.7 16.5 3 16 M 15 24 V 20.5 C 15 19.5 15.1 19.1 14.5 18.5 C 17.3 18.2 20 17.1 20 12.5 A 4.6 4.6 0 0 0 18.7 9.3 A 4.2 4.2 0 0 0 18.6 6.1 S 17.5 5.8 15.1 7.4 A 12.3 12.3 0 0 0 8.9 7.4 C 6.5 5.8 5.4 6.1 5.4 6.1 A 4.2 4.2 0 0 0 5.3 9.3 A 4.6 4.6 0 0 0 4 12.5 C 4 17.1 6.7 18.2 9.5 18.5 C 8.9 19.1 8.9 19.7 9 20.5 V 24",
                IsStroke = true, StrokeWidth = 1.6
            },
            new() {
                Id = "Icon_Facebook_Filled", Category = IconCategory.Social,
                NameAr = "Facebook (ممتلئ)", NameEn = "Facebook (Filled)",
                SourceProject = "XLUnlocker",
                PathData = "M12 2.04C6.5 2.04 2 6.53 2 12.06C2 17.06 5.66 21.21 10.44 21.96V14.96H7.9V12.06H10.44V9.85C10.44 7.34 11.93 5.96 14.22 5.96C15.31 5.96 16.45 6.15 16.45 6.15V8.62H15.19C13.95 8.62 13.56 9.39 13.56 10.18V12.06H16.34L15.89 14.96H13.56V21.96A10 10 0 0 0 22 12.06C22 6.53 17.5 2.04 12 2.04Z"
            },
            new() {
                Id = "Icon_Facebook_Outline", Category = IconCategory.Social,
                NameAr = "Facebook (خطي)", NameEn = "Facebook (Outline)",
                SourceProject = "KeyStatus",
                PathData = "M 7 10 V 14 H 10 V 21 H 14 V 14 H 17 L 18 10 H 14 V 8 A 1 1 0 0 1 15 7 H 18 V 3 H 15 A 5 5 0 0 0 10 8 V 10 H 7",
                IsStroke = true, StrokeWidth = 1.7
            }
        };

        public static List<IconCategoryGroup> BuildGroups(IconCategory filter, string? query, bool isArabic)
        {
            string q = (query ?? "").Trim();

            var filtered = All.Where(entry =>
            {
                if (filter != IconCategory.All && entry.Category != filter)
                    return false;

                if (q.Length == 0)
                    return true;

                return entry.NameAr.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || entry.NameEn.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || entry.Id.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || entry.SourceProject.Contains(q, StringComparison.OrdinalIgnoreCase)
                    || entry.ModeLabelMatches(q);
            }).ToList();

            var order = new[]
            {
                IconCategory.Nav,
                IconCategory.Window,
                IconCategory.Actions,
                IconCategory.Status,
                IconCategory.Social
            };

            string copyData = isArabic ? "نسخ Data" : "Copy Data";

            var groups = new List<IconCategoryGroup>();
            foreach (var cat in order)
            {
                var catEntries = filtered.Where(x => x.Category == cat).ToList();
                if (catEntries.Count == 0) continue;

                groups.Add(new IconCategoryGroup
                {
                    Category = cat,
                    GroupTitle = GetCategoryTitle(cat, isArabic),
                    CountText = isArabic ? $"{catEntries.Count} أيقونة" : $"{catEntries.Count}",
                    Items = catEntries.Select(e => new IconDisplayItem
                    {
                        Id = e.Id,
                        Title = isArabic ? e.NameAr : e.NameEn,
                        SourceProject = e.SourceProject,
                        IsComposite = e.IsComposite,
                        PathData = e.PathData,
                        CompositeXaml = e.CompositeXaml,
                        CompositePreviewBuilder = e.CompositePreviewBuilder,
                        IsStroke = e.IsStroke,
                        StrokeWidth = e.StrokeWidth,
                        KeepLtr = e.KeepLtr,
                        CopyDataLabel = copyData,
                        CopyXamlLabel = e.IsComposite
                            ? (isArabic ? "نسخ XAML" : "Copy XAML")
                            : (isArabic ? "نسخ Path" : "Copy Path")
                    }).ToList()
                });
            }

            return groups;
        }

        private static bool ModeLabelMatches(this IconCatalogEntry entry, string q)
        {
            if (entry.IsComposite)
                return "Composite".Contains(q, StringComparison.OrdinalIgnoreCase)
                    || "مركب".Contains(q, StringComparison.OrdinalIgnoreCase)
                    || "مركّب".Contains(q, StringComparison.OrdinalIgnoreCase);

            string mode = entry.IsStroke ? "Stroke" : "Fill";
            string modeAr = entry.IsStroke ? "خطي" : "تعبئة";
            return mode.Contains(q, StringComparison.OrdinalIgnoreCase)
                || modeAr.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetCategoryTitle(IconCategory cat, bool isArabic) => cat switch
        {
            IconCategory.Nav => isArabic ? "التنقل، الشعار والتخطيط" : "Navigation, Brand & Layout",
            IconCategory.Window => isArabic ? "أزرار النافذة، الخروج والأسهم" : "Window Controls, Exit & Arrows",
            IconCategory.Actions => isArabic ? "الإجراءات، الملفات والحافظة" : "Actions, Files & Clipboard",
            IconCategory.Status => isArabic ? "الحالة، الثيمات وأيقونات النظام" : "Status, Themes & System",
            IconCategory.Social => isArabic ? "روابط التواصل والمطوّر" : "Social & Developer Links",
            _ => isArabic ? "الكل" : "All"
        };
    }
}
