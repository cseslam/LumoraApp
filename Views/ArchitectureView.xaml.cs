using System.Collections.Generic;
using System.Windows.Controls;

namespace LumoraApp.Views
{
    public class SectionSummaryItem
    {
        public string Title { get; set; } = "";
        public string Summary { get; set; } = "";
    }

    public partial class ArchitectureView : UserControl
    {
        public ArchitectureView()
        {
            InitializeComponent();
        }

        public void ApplyLanguage(bool isAr)
        {
            if (icSectionsGuide == null) return;
            icSectionsGuide.ItemsSource = isAr
                ? new List<SectionSummaryItem>
                {
                    new() { Title = "01 • الثيمات والألوان الديناميكية", Summary = "لوحات Dark / Light قابلة للتبديل لحظياً مع مزامنة إطار النافذة." },
                    new() { Title = "02 • محرك التدويل و RTL/LTR", Summary = "تغيير اللغة والاتجاه تلقائياً مع حماية حقول الأكواد RtlAwareKeyTextBox." },
                    new() { Title = "03 • شريط العنوان المخصص", Summary = "شريط عنوان WindowChrome مع أوضاع التعتيم وقائمة السياق المودرن." },
                    new() { Title = "04 • شريط المهام والإقلاع", Summary = "أيقونة شريط المهام بدقة DPI متعددة مع تشغيل صامت بالخلفية." },
                    new() { Title = "05 • بطاقات الحوار المنبثقة", Summary = "عنصر ModalDialog بسحب وحصر حدود وتحجيم زاوي مرن." },
                    new() { Title = "06 • عناصر التحكم والحركة", Summary = "أزرار، قوائم منسدلة، جداول منحنية متدرجة، ToggleSwitch و SegmentedSwitch." },
                    new() { Title = "07 • محرك الفوكس والتنقل", Summary = "إطار تركيز عصري لـ Tab مع إخفاء تلقائي عند النقر أو إغلاق الحوارات." },
                    new() { Title = "08 • نظام التلميحات المتطور", Summary = "تلميحات ناعمة وتلميحات جانبية بسهم أو بدون سهم عبر SidebarHelper." },
                    new() { Title = "09 • الأشرطة الجانبية المتحركة", Summary = "محرك AttachSidebar موحد مع طي/توسيع، مؤشر شريط/تظليل، وزر خروج." },
                    new() { Title = "10 • النوافذ المستقلة", Summary = "نوافذ MsgBox و ReportWindow جاهزة وموحدة مع الثيم واللغة." }
                }
                : new List<SectionSummaryItem>
                {
                    new() { Title = "01 • Dynamic Themes & Palettes", Summary = "Instant Light / Dark switching with native DWM and overlay border sync." },
                    new() { Title = "02 • Localization & RTL/LTR", Summary = "Runtime language & FlowDirection switching with RtlAwareKeyTextBox." },
                    new() { Title = "03 • Custom TitleBar Engine", Summary = "WindowChrome integration, inactive dimming options, and modern SysMenu." },
                    new() { Title = "04 • System Tray & Startup", Summary = "DPI-aware LumoraTrayIcon with silent startup registry management." },
                    new() { Title = "05 • Clamped Modal Dialogs", Summary = "Draggable, corner-resizable ModalDialog clamped inside host bounds." },
                    new() { Title = "06 • Controls & Motion Switches", Summary = "Rounded tables with cascading resize, ToggleSwitch, and SegmentedSwitch." },
                    new() { Title = "07 • Modern Focus Engine", Summary = "Clean Tab focus glow without Win32 dots or stray click outlines." },
                    new() { Title = "08 • Advanced ToolTip System", Summary = "Soft ToolTips plus Sidebar ToolTips with WithArrow / WithoutArrow modes." },
                    new() { Title = "09 • Unified Animated Sidebar", Summary = "AttachSidebar engine with collapse/expand, bar/pill modes, and exit action." },
                    new() { Title = "10 • Standalone Windows", Summary = "Theme-synced, bilingual MsgBox and ReportWindow diagnostics dialogs." }
                };
        }
    }
}
