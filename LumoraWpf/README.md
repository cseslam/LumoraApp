<a id="top"></a>
# 🌟 LumoraWpf — Modern WPF UI & Shell Framework

> **[🇬🇧 English Guide](#english-guide)** &nbsp;|&nbsp; **[🇸🇦 الدليل العربي](#arabic-guide)** &nbsp;|&nbsp; **[📁 Structure / الهيكل](#modular-structure)**

---

<a id="english-guide"></a>
## 🇬🇧 English Guide

[⬆️ Top](#top) &nbsp;|&nbsp; [🇸🇦 العربية](#arabic-guide) &nbsp;|&nbsp; [📁 Structure](#modular-structure)

### #️⃣ Copy `LumoraWpf/` into any `.NET Windows` WPF project
- **Auto-enabled via `LumoraWindowStyle`:** `01` Themes · `02` Localization & RTL *(incl. ContextMenu fix)* · `03` Custom TitleBar · `06` Controls · `07` Modern Focus · `08` ToolTips
- **Called on demand:** `04` System Tray & Startup · `05` `ModalDialog` · `09` Animated Sidebar · `10` Standalone Windows (`MsgBox` & `ReportWindow`) · `LumoraCore R5` JSON Persistence

### 1️⃣ Merge Once in `App.xaml`
```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="LumoraWpf/LumoraStyles.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```
> **Note:** This step loads resources only — continue to Step `2️⃣` to activate `LumoraWindowStyle`.

**Namespaces (when needed):**
- **XAML:** `xmlns:lumora="clr-namespace:Lumora.Wpf"`
- **C#:** `using Lumora.Wpf;` *(add `using Lumora.Wpf.Windows;` for `MsgBox` / `ReportWindow`)*

### 2️⃣ Enable on Windows — **0 lines of C#**

**1. Project-Wide (`App.xaml`)** — *Apply once to all standard windows at runtime:*  
Place inside `<ResourceDictionary>` after `MergedDictionaries`:
```xml
<Style TargetType="Window" BasedOn="{StaticResource LumoraWindowStyle}"/>
```
> **Transparent windows:** Add `Style="{x:Null}"` on any custom window using `AllowsTransparency="True"` to opt out.

**2. Per-Window (`MainWindow.xaml`)** — *For a specific window + live VS Designer preview (`TitleBarTrailing` is optional):*
```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:lumora="clr-namespace:Lumora.Wpf"
        Title="My App" Width="960" Height="640"
        WindowStyle="None"
        Style="{StaticResource LumoraWindowStyle}">

    <lumora:LumoraFrame>
        <lumora:LumoraFrame.TitleBarTrailing>
            <Button Style="{StaticResource TitleMoreButtonStyle}"/>
        </lumora:LumoraFrame.TitleBarTrailing>

        <Grid><!-- Your window content --></Grid>
    </lumora:LumoraFrame>
</Window>
```
- **`WindowStyle="None"`:** Hides the OS title bar in VS Designer; runtime `WindowChrome` handles resize & snap automatically.
- **`<lumora:LumoraFrame>`:** Optional at runtime (`LumoraWindowStyle` works without it); use it for live TitleBar preview in VS Designer or `TitleBarLeading` / `TitleBarCenter` / `TitleBarTrailing`.

### 3️⃣ Customize at Any Scope (4-Level Map)
> **Rule:** Pick **XAML or C#** at any scope — more specific wins: `Element` > `Window` > `Project-Wide` > `Default`.

| Scope | XAML | C# |
| :--- | :--- | :--- |
| **1. Default** | Built into `LumoraWindowStyle` | `LumoraWpf/Core/` (`SECTION 01`–`10`) |
| **2. Project-Wide** | `App.xaml` (`Window` Style) | `App.xaml.cs` (`OnStartup`) — `ConfigureDefaults(...)` |
| **3. Per-Window** | `MainWindow.xaml` (`lumora:LumoraCore.*`) | `MainWindow.xaml.cs` (`MainWindow()`) — `ConfigureWindow(...)` |
| **4. Per-Element** | `ModalDialog`, `SegmentedSwitch`, `DataGridHelper`, `SidebarHelper` | `AttachSidebar`, `AttachTrayIcon`, `ShowMsgBox`, `ShowReport` |

*All options below are optional — override only what you need (full property list in Step `4️⃣`).*

**Option A — XAML:**
```xml
<!-- 1) App.xaml (Project-Wide defaults) -->
<Style TargetType="Window" BasedOn="{StaticResource LumoraWindowStyle}">
    <Setter Property="lumora:LumoraCore.TitleBarHeight" Value="42"/>
    <Setter Property="lumora:LumoraCore.SidebarToolTipMode" Value="WithoutArrow"/>
</Style>

<!-- 2) MainWindow.xaml (Per-Window override) -->
<Window ... WindowStyle="None" Style="{StaticResource LumoraWindowStyle}"
        lumora:LumoraCore.Theme="Dark"
        lumora:LumoraCore.Language="ar"
        lumora:LumoraCore.CanMinimize="False"
        lumora:LumoraCore.PersistWindowState="True">
```

**Option B — C#:**
```csharp
// 1) App.xaml.cs — Project-Wide defaults (inside OnStartup):
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    LumoraCore.ConfigureDefaults(
        theme: LumoraCore.ThemeMode.System,
        language: "system",
        titleBarHeight: 42,
        sidebarToolTipMode: SidebarTipMode.WithoutArrow);
}

// 2) MainWindow.xaml.cs — Single Window (inside MainWindow() constructor):
LumoraCore.ConfigureWindow(
    this,
    titleBarHeight: 38,
    canMinimize: false,
    persistWindowState: true);

// 3) Single-property shortcut or runtime switch (Click / OnStartup):
LumoraCore.SetTitleBarHeight(this, 38);           // Any Set*(this, val) for this Window
LumoraCore.ApplyTheme(LumoraCore.ThemeMode.Dark); // Live Theme switch for the whole app
LumoraCore.ApplyLanguage("system");               // Live Language switch for the whole app
```

### 4️⃣ Quick Reference — Properties & Modules

#### A. Auto-Shell Properties
> **Usage:** `lumora:LumoraCore.*` in XAML, or `LumoraCore.ConfigureDefaults(...)` / `ConfigureWindow(this, ...)` / `Set*(this, ...)` in C# *(see Step `3️⃣` examples)*.  
> **Sources:** `SEC XX` = `Core/0X_*.cs` · `R5` = `LumoraCore.cs` (`#region 5`)

| Property | Default | Values | Source |
| :--- | :---: | :--- | :---: |
| `Theme` | `null` *(Light)* | `Light` \| `Dark` \| `System` | `SEC 01` |
| `Language` | `null` *(`"en"`)* | `"ar"` \| `"en"` \| `"system"` *(else `"en"`)* | `SEC 02` |
| `enableContextMenuRtlFix` *(`ConfigureDefaults` only)* | `True` | `True` \| `False` *(Win32 menu RTL fix)* | `SEC 02` |
| `EnableTitleBar` | `True` | `True` \| `False` | `SEC 03` |
| `TitleBarHeight` | `38` | `double` *(pixels)* | `SEC 03` |
| `TitleBarMenuMode` | `Modern` | `Modern` \| `Classic` \| `None` | `SEC 03` |
| `CaptionButtonMode` | `Classic` | `Classic` \| `Rounded` | `SEC 03` |
| `AppMenuMode` | `None` | `None` \| `IconWithArrow` \| `DotsBeforeIcon` | `SEC 03` |
| `AppMenu` | `null` | `ContextMenu` *(custom; else built-in default)* | `SEC 03` |
| `InactiveEffect` | `ElementsOnly` | `None` \| `ElementsOnly` \| `Full` | `SEC 03` |
| `ShowWindowIcon` / `ShowWindowTitle` / `ShowCaptionButtons` / `CanMinimize` / `CanMaximize` | `True` | `True` \| `False` | `SEC 03` |
| `MinimizeButtonState` / `MaximizeButtonState` / `CloseButtonState` | `Visible` | `Visible` \| `Disabled` \| `Collapsed` | `SEC 03` |
| `ShowTitleBarLeading` / `ShowTitleBarCenter` / `ShowTitleBarTrailing` | `True` | `True` \| `False` *(toggle slot visibility)* | `SEC 03` |
| `TitleBarLeading` | `null` | `XAML (UIElement)` *(after app title)* | `SEC 03` |
| `TitleBarCenter` | `null` | `XAML (UIElement)` *(at TitleBar center)* | `SEC 03` |
| `TitleBarTrailing` | `null` | `XAML (UIElement)` *(before caption buttons)* | `SEC 03` |
| `AutoControlsStyle` | `True` | `True` \| `False` *(TextBox, Button, DataGrid, ListView, Scroll)* | `SEC 06` |
| `EnableModernFocus` / `SuppressFocusOnModalExit` / `ClearFocusOnClickAnywhere` | `True` | `True` \| `False` | `SEC 07` |
| `EnableToolTips` | `True` | `True` \| `False` | `SEC 08` |
| `SidebarToolTipMode` | `WithArrow` | `WithArrow` \| `WithoutArrow` | `SEC 08–09` |
| `PersistWindowState` | `False` | `True` \| `False` *(auto-save bounds & state)* | `R5` |
| `PersistAppName` | `null` | `string` *(e.g. `"MyApp"`)* | `R5` |

#### B. Element & Helper Properties
> **Usage:** Set `<lumora:*>` properties directly on the tag, and `lumora:*Helper.*` on the parent element *(or `Set*(element, ...)` in C#)*.

| Parent Element | Class | Property | Values |
| :--- | :--- | :--- | :--- |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `Title` | `string` *(default: `"Dialog"`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `IsOpen` | `True` \| `False` *(default: `False`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `CardWidth` | `double` *(default: `420`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `CardHeight` | `double` *(default: `NaN` / `Auto`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `MinCardWidth` | `double` *(default: `300`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `MinCardHeight` | `double` *(default: `180`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `CloseOnEscape` | `True` \| `False` *(default: `True`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `CloseOnBackdropClick` | `True` \| `False` *(default: `False`)* |
| Last child before root `</Grid>` | `<lumora:ModalDialog>` | `CanResize` | `True` \| `False` *(default: `True`)* |
| `<Border>` *(Sidebar)* | `lumora:SidebarHelper.*` | `IsExpanded` | `True` \| `False` *(default: `False`)* |
| `<Border>` *(Sidebar)* | `lumora:SidebarHelper.*` | `ToolTipMode` | `WithArrow` \| `WithoutArrow` *(default: `WithArrow`)* |
| `<Border>` *(Sidebar)* | `lumora:SidebarHelper.*` | `SelectionMode` | `HighlightWithBar` \| `HighlightOnly` *(default: `HighlightWithBar`)* |
| Any container | `<lumora:SegmentedSwitch>` | `CornerRadius` | `CornerRadius` *(default: `"8"`)* |
| Any container | `<lumora:SegmentedSwitch>` | `ThumbCornerRadius` | `CornerRadius` *(default: `"6"`)* |
| Any container | `<lumora:SegmentedSwitch>` | `AnimationDurationMs` | `double` *(default: `200`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `CornerRadius` | `CornerRadius` *(default: `"4"`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `KeepIconLtr` | `True` \| `False` *(default: `False`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `IconPlacement` | `Leading` \| `Trailing` *(default: `Leading`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `OpenMenuOnClick` | `True` \| `False` *(default: `False`)* |
| `<TextBox>` | `lumora:TextBoxHelper.*` | `EnableCustomDelete` | `True` \| `False` *(default: `False`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `CornerRadius` | `CornerRadius` *(default: `"8"`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `InnerCornerRadius` | `CornerRadius` *(default: `"7"`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `AutoProportionalResize` | `True` \| `False` *(default: `False`)* |
| `<DataGridColumn>` | `lumora:DataGridHelper.*` | `MinWidth` | `double` *(default: `0`)* |
| `<ListView>` | `lumora:GridViewHelper.*` | `AutoProportionalResize` | `True` \| `False` *(default: `False`)* |
| `<GridViewColumn>` | `lumora:GridViewHelper.*` | `MinWidth` | `double` *(default: `0`)* |
| `<GridViewColumn>` | `lumora:GridViewHelper.*` | `MaxWidth` | `double` *(default: `∞`)* |
| `<Border>` | `lumora:BorderHelper.*` | `CornerRadius` | `CornerRadius` *(default: `"0"`)* |
| `<Border>` | `lumora:BorderHelper.*` | `ClipToBounds` | `True` \| `False` *(default: `False`)* |
| `<DataGrid>` / `<ListView>` / `<ScrollViewer>` | `lumora:ScrollViewerHelper.*` | `PassThroughWheel` | `True` \| `False` *(default: `False`)* |

#### C. On-Demand Modules & JSON Persistence
> **Usage:** Copy the ready snippet and place it at the listed call site.

| Module | Where to Call | Snippet |
| :--- | :--- | :--- |
| **SEC 03 • Single Instance** | `App.xaml.cs` *(before `base.OnStartup`)* | `if (!LumoraCore.SetInstanceMode(InstanceMode.Single)) return;` |
| **SEC 04 • Tray & Startup** | `MainWindow.xaml.cs` *(after `InitializeComponent`)* / any C# event | `LumoraCore.AttachTrayIcon(this, "MyApp", closeToTray: true);`<br>`LumoraCore.SetStartupWithWindows(true);` |
| **SEC 05 • Modal Dialog** | `MainWindow.xaml` *(last child before root `</Grid>`)* | `<lumora:ModalDialog x:Name="MyModal"/>`<br>`MyModal.Show();` |
| **SEC 09 • Sidebar** | `MainWindow.xaml.cs` *(after `InitializeComponent`)* | `LumoraCore.AttachSidebar(SidebarBorder, SidebarCol, BtnHamburger);` |
| **SEC 10 • Windows** | Any C# event or method | `LumoraCore.ShowMsgBox("Saved!", "Done");`<br>`LumoraCore.ShowReport(items, title: "Report", outputFolder: dir, owner: this);` |
| **R5 • JSON Settings** | `App.xaml.cs` (`OnStartup`) / any C# class or event | `var cfg = LumoraCore.LoadSettings<AppSettings>("MyApp");`<br>`LumoraCore.SaveSettings(cfg, "MyApp");` |

---

<a id="arabic-guide"></a>
## 🇸🇦 الدليل العربي

[⬆️ للأعلى](#top) &nbsp;|&nbsp; [🇬🇧 English](#english-guide) &nbsp;|&nbsp; [📁 الهيكل](#modular-structure)

### #️⃣ انسخ مجلد `LumoraWpf/` إلى أي مشروع `.NET Windows` WPF
- **يعمل تلقائيًا مع `LumoraWindowStyle`:** `01` الثيمات · `02` اللغة وRTL *(مع إصلاح قوائم السياق)* · `03` شريط العنوان · `06` ستايل العناصر · `07` الفوكس العصري · `08` التلميحات
- **تُستدعى عند الحاجة:** `04` أيقونة شريط المهام والإقلاع · `05` `ModalDialog` · `09` الشريط الجانبي المتحرك · `10` النوافذ المستقلة (`MsgBox` و`ReportWindow`) · `LumoraCore R5` حفظ JSON

### 1️⃣ الدمج لمرة واحدة في `App.xaml`
```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="LumoraWpf/LumoraStyles.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```
> **ملاحظة:** هذه الخطوة تحمّل الموارد فقط — انتقل للخطوة `2️⃣` لتفعيل `LumoraWindowStyle`.

**مساحات الأسماء (عند الحاجة):**
- **XAML:** `xmlns:lumora="clr-namespace:Lumora.Wpf"`
- **C#:** `using Lumora.Wpf;` *(وأضف `using Lumora.Wpf.Windows;` لاستخدام `MsgBox` أو `ReportWindow`)*

### 2️⃣ التفعيل على النوافذ — **بدون أي سطر C#**

**1. على مستوى المشروع كله (`App.xaml`)** — *لتطبيق الستايل مرة واحدة على جميع النوافذ العادية وقت التشغيل:*  
أضفه داخل `<ResourceDictionary>` بعد `MergedDictionaries`:
```xml
<Style TargetType="Window" BasedOn="{StaticResource LumoraWindowStyle}"/>
```
> **النوافذ الشفافة:** أضف `Style="{x:Null}"` على أي نافذة مخصصة تستخدم `AllowsTransparency="True"` لاستثنائها.

**2. على مستوى نافذة محددة (`MainWindow.xaml`)** — *لنافذة جديدة أو موجودة + معاينة حية في المصمم (`TitleBarTrailing` اختياري):*
```xml
<Window x:Class="MyApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:lumora="clr-namespace:Lumora.Wpf"
        Title="تطبيقي" Width="960" Height="640"
        WindowStyle="None"
        Style="{StaticResource LumoraWindowStyle}">

    <lumora:LumoraFrame>
        <lumora:LumoraFrame.TitleBarTrailing>
            <Button Style="{StaticResource TitleMoreButtonStyle}"/>
        </lumora:LumoraFrame.TitleBarTrailing>

        <Grid><!-- محتوى النافذة هنا --></Grid>
    </lumora:LumoraFrame>
</Window>
```
- **`WindowStyle="None"`:** تخفي شريط ويندوز الافتراضي داخل مصمم Visual Studio؛ ووقت التشغيل يضبط `WindowChrome` التحجيم والمحاذاة تلقائيًا.
- **`<lumora:LumoraFrame>`:** اختيارية وقت التشغيل (`LumoraWindowStyle` يعمل بدونها)؛ تُستخدم لمعاينة شريط العنوان حيًا في المصمم أو لإضافة `TitleBarLeading` / `TitleBarCenter` / `TitleBarTrailing`.

### 3️⃣ التخصيص في أي مستوى (خريطة 4 مستويات)
> **القاعدة:** اختر **XAML أو C#** في أي مستوى — والأخص يغلب الأعم: `العنصر` ← `النافذة` ← `المشروع` ← `الافتراضي`.

| المستوى | XAML | C# |
| :--- | :--- | :--- |
| **1. الافتراضي** | مدمج في `LumoraWindowStyle` | `LumoraWpf/Core/` (`SECTION 01`–`10`) |
| **2. المشروع كله** | `App.xaml` (ستايل `Window`) | `App.xaml.cs` (`OnStartup`) — `ConfigureDefaults(...)` |
| **3. نافذة واحدة** | `MainWindow.xaml` (`lumora:LumoraCore.*`) | `MainWindow.xaml.cs` (`MainWindow()`) — `ConfigureWindow(...)` |
| **4. عنصر محدد** | `ModalDialog`، `SegmentedSwitch`، `DataGridHelper`، `SidebarHelper` | `AttachSidebar`، `AttachTrayIcon`، `ShowMsgBox`، `ShowReport` |

*جميع الخيارات التالية اختيارية — مرّر فقط ما تريد تغييره (القائمة الكاملة للخصائص في الخطوة `4️⃣`).*

**الخيار أ — XAML:**
```xml
<!-- 1) App.xaml (إعدادات عامة للمشروع كله) -->
<Style TargetType="Window" BasedOn="{StaticResource LumoraWindowStyle}">
    <Setter Property="lumora:LumoraCore.TitleBarHeight" Value="42"/>
    <Setter Property="lumora:LumoraCore.SidebarToolTipMode" Value="WithoutArrow"/>
</Style>

<!-- 2) MainWindow.xaml (تخصيص نافذة واحدة) -->
<Window ... WindowStyle="None" Style="{StaticResource LumoraWindowStyle}"
        lumora:LumoraCore.Theme="Dark"
        lumora:LumoraCore.Language="ar"
        lumora:LumoraCore.CanMinimize="False"
        lumora:LumoraCore.PersistWindowState="True">
```

**الخيار ب — C#:**
```csharp
// 1) App.xaml.cs — إعدادات عامة للمشروع كله (داخل OnStartup):
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    LumoraCore.ConfigureDefaults(
        theme: LumoraCore.ThemeMode.System,
        language: "system",
        titleBarHeight: 42,
        sidebarToolTipMode: SidebarTipMode.WithoutArrow);
}

// 2) MainWindow.xaml.cs — تخصيص هذه النافذة فقط (داخل دالة البناء MainWindow()):
LumoraCore.ConfigureWindow(
    this,
    titleBarHeight: 38,
    canMinimize: false,
    persistWindowState: true);

// 3) تعديل خاصية واحدة أو تبديل فوري وقت التشغيل (في حدث Click أو OnStartup):
LumoraCore.SetTitleBarHeight(this, 38);           // أي Set*(this, ...) لهذه النافذة
LumoraCore.ApplyTheme(LumoraCore.ThemeMode.Dark); // تبديل الثيم فوريًا للتطبيق كله
LumoraCore.ApplyLanguage("system");               // تبديل اللغة فوريًا للتطبيق كله
```

### 4️⃣ المرجع السريع — الخصائص والوحدات

#### أ. خصائص الشيل التلقائي
> **الاستخدام:** في XAML عبر `lumora:LumoraCore.*`، أو في C# عبر `LumoraCore.ConfigureDefaults(...)` / `ConfigureWindow(this, ...)` / `Set*(this, ...)` *(راجع أمثلة الخطوة `3️⃣`)*.  
> **المصادر:** `SEC XX` = `Core/0X_*.cs` · `R5` = `LumoraCore.cs` (`#region 5`)

| الخاصية | الافتراضي | القيم المتاحة | المصدر |
| :--- | :---: | :--- | :---: |
| `Theme` | `null` *(Light)* | `Light` \| `Dark` \| `System` | `SEC 01` |
| `Language` | `null` *(`"en"`)* | `"ar"` \| `"en"` \| `"system"` *(وإلا `"en"`)* | `SEC 02` |
| `enableContextMenuRtlFix` *(`ConfigureDefaults` فقط)* | `True` | `True` \| `False` *(إصلاح اتجاه قوائم Win32)* | `SEC 02` |
| `EnableTitleBar` | `True` | `True` \| `False` | `SEC 03` |
| `TitleBarHeight` | `38` | `double` *(بالبكسل)* | `SEC 03` |
| `TitleBarMenuMode` | `Modern` | `Modern` \| `Classic` \| `None` | `SEC 03` |
| `CaptionButtonMode` | `Classic` | `Classic` \| `Rounded` | `SEC 03` |
| `AppMenuMode` | `None` | `None` \| `IconWithArrow` \| `DotsBeforeIcon` | `SEC 03` |
| `AppMenu` | `null` | `ContextMenu` *(مخصصة؛ وإلا القائمة الافتراضية)* | `SEC 03` |
| `InactiveEffect` | `ElementsOnly` | `None` \| `ElementsOnly` \| `Full` | `SEC 03` |
| `ShowWindowIcon` / `ShowWindowTitle` / `ShowCaptionButtons` / `CanMinimize` / `CanMaximize` | `True` | `True` \| `False` | `SEC 03` |
| `MinimizeButtonState` / `MaximizeButtonState` / `CloseButtonState` | `Visible` | `Visible` \| `Disabled` \| `Collapsed` | `SEC 03` |
| `ShowTitleBarLeading` / `ShowTitleBarCenter` / `ShowTitleBarTrailing` | `True` | `True` \| `False` *(إظهار/إخفاء كل فتحة)* | `SEC 03` |
| `TitleBarLeading` | `null` | `XAML (UIElement)` *(تظهر بعد عنوان البرنامج)* | `SEC 03` |
| `TitleBarCenter` | `null` | `XAML (UIElement)` *(تظهر وسط الشريط)* | `SEC 03` |
| `TitleBarTrailing` | `null` | `XAML (UIElement)` *(تظهر قبل أزرار التحكم)* | `SEC 03` |
| `AutoControlsStyle` | `True` | `True` \| `False` *(TextBox, Button, DataGrid, ListView, Scroll)* | `SEC 06` |
| `EnableModernFocus` / `SuppressFocusOnModalExit` / `ClearFocusOnClickAnywhere` | `True` | `True` \| `False` | `SEC 07` |
| `EnableToolTips` | `True` | `True` \| `False` | `SEC 08` |
| `SidebarToolTipMode` | `WithArrow` | `WithArrow` \| `WithoutArrow` | `SEC 08–09` |
| `PersistWindowState` | `False` | `True` \| `False` *(حفظ أبعاد وموضع النافذة)* | `R5` |
| `PersistAppName` | `null` | `string` *(مثل `"MyApp"`)* | `R5` |

#### ب. خصائص العناصر والأدوات المساعدة
> **الاستخدام:** ضَع خصائص `<lumora:*>` داخل الوسم مباشرةً، وخصائص `lumora:*Helper.*` على العنصر الأب *(أو عبر `Set*(element, ...)` في C#)*.

| العنصر الأب | الكلاس | الخاصية | القيم المتاحة |
| :--- | :--- | :--- | :--- |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `Title` | `string` *(افتراضي: `"Dialog"`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `IsOpen` | `True` \| `False` *(افتراضي: `False`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `CardWidth` | `double` *(افتراضي: `420`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `CardHeight` | `double` *(افتراضي: `NaN` / `Auto`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `MinCardWidth` | `double` *(افتراضي: `300`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `MinCardHeight` | `double` *(افتراضي: `180`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `CloseOnEscape` | `True` \| `False` *(افتراضي: `True`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `CloseOnBackdropClick` | `True` \| `False` *(افتراضي: `False`)* |
| آخر عنصر قبل `</Grid>` الرئيسي | `<lumora:ModalDialog>` | `CanResize` | `True` \| `False` *(افتراضي: `True`)* |
| `<Border>` *(الشريط الجانبي)* | `lumora:SidebarHelper.*` | `IsExpanded` | `True` \| `False` *(افتراضي: `False`)* |
| `<Border>` *(الشريط الجانبي)* | `lumora:SidebarHelper.*` | `ToolTipMode` | `WithArrow` \| `WithoutArrow` *(افتراضي: `WithArrow`)* |
| `<Border>` *(الشريط الجانبي)* | `lumora:SidebarHelper.*` | `SelectionMode` | `HighlightWithBar` \| `HighlightOnly` *(افتراضي: `HighlightWithBar`)* |
| أي حاوية | `<lumora:SegmentedSwitch>` | `CornerRadius` | `CornerRadius` *(افتراضي: `"8"`)* |
| أي حاوية | `<lumora:SegmentedSwitch>` | `ThumbCornerRadius` | `CornerRadius` *(افتراضي: `"6"`)* |
| أي حاوية | `<lumora:SegmentedSwitch>` | `AnimationDurationMs` | `double` *(افتراضي: `200`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `CornerRadius` | `CornerRadius` *(افتراضي: `"4"`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `KeepIconLtr` | `True` \| `False` *(افتراضي: `False`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `IconPlacement` | `Leading` \| `Trailing` *(افتراضي: `Leading`)* |
| `<Button>` | `lumora:ButtonHelper.*` | `OpenMenuOnClick` | `True` \| `False` *(افتراضي: `False`)* |
| `<TextBox>` | `lumora:TextBoxHelper.*` | `EnableCustomDelete` | `True` \| `False` *(افتراضي: `False`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `CornerRadius` | `CornerRadius` *(افتراضي: `"8"`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `InnerCornerRadius` | `CornerRadius` *(افتراضي: `"7"`)* |
| `<DataGrid>` | `lumora:DataGridHelper.*` | `AutoProportionalResize` | `True` \| `False` *(افتراضي: `False`)* |
| `<DataGridColumn>` | `lumora:DataGridHelper.*` | `MinWidth` | `double` *(افتراضي: `0`)* |
| `<ListView>` | `lumora:GridViewHelper.*` | `AutoProportionalResize` | `True` \| `False` *(افتراضي: `False`)* |
| `<GridViewColumn>` | `lumora:GridViewHelper.*` | `MinWidth` | `double` *(افتراضي: `0`)* |
| `<GridViewColumn>` | `lumora:GridViewHelper.*` | `MaxWidth` | `double` *(افتراضي: `∞`)* |
| `<Border>` | `lumora:BorderHelper.*` | `CornerRadius` | `CornerRadius` *(افتراضي: `"0"`)* |
| `<Border>` | `lumora:BorderHelper.*` | `ClipToBounds` | `True` \| `False` *(افتراضي: `False`)* |
| `<DataGrid>` / `<ListView>` / `<ScrollViewer>` | `lumora:ScrollViewerHelper.*` | `PassThroughWheel` | `True` \| `False` *(افتراضي: `False`)* |

#### ج. الوحدات عند الحاجة وحفظ JSON
> **الاستخدام:** انسخ الكود الجاهز وضعه في مكان الاستدعاء الموضح لكل وحدة.

| الوحدة | مكان الاستدعاء | الكود الجاهز |
| :--- | :--- | :--- |
| **SEC 03 • النسخة الواحدة** | `App.xaml.cs` *(قبل `base.OnStartup`)* | `if (!LumoraCore.SetInstanceMode(InstanceMode.Single)) return;` |
| **SEC 04 • التراي والإقلاع** | `MainWindow.xaml.cs` *(بعد `InitializeComponent`)* / أي حدث C# | `LumoraCore.AttachTrayIcon(this, "MyApp", closeToTray: true);`<br>`LumoraCore.SetStartupWithWindows(true);` |
| **SEC 05 • الحوار المنبثق** | `MainWindow.xaml` *(آخر عنصر قبل `</Grid>` الرئيسي)* | `<lumora:ModalDialog x:Name="MyModal"/>`<br>`MyModal.Show();` |
| **SEC 09 • الشريط الجانبي** | `MainWindow.xaml.cs` *(بعد `InitializeComponent`)* | `LumoraCore.AttachSidebar(SidebarBorder, SidebarCol, BtnHamburger);` |
| **SEC 10 • النوافذ المستقلة** | أي حدث أو دالة C# | `LumoraCore.ShowMsgBox("تم الحفظ!", "نجاح");`<br>`LumoraCore.ShowReport(items, title: "التقرير", outputFolder: dir, owner: this);` |
| **R5 • حفظ JSON** | `App.xaml.cs` (`OnStartup`) / أي كلاس أو حدث C# | `var cfg = LumoraCore.LoadSettings<AppSettings>("MyApp");`<br>`LumoraCore.SaveSettings(cfg, "MyApp");` |

---

<a id="modular-structure"></a>
## 📁 Modular Structure / الهيكل المعياري (`LumoraWpf/`)

[⬆️ Top / للأعلى](#top) &nbsp;|&nbsp; [🇬🇧 English](#english-guide) &nbsp;|&nbsp; [🇸🇦 العربية](#arabic-guide)

**🇬🇧 Quick Rules:**
- **Search `SECTION XX`:** Locate any feature across `LumoraStyles.xaml`, `Core/0X_*.cs`, and `LumoraCore.cs` (`[CORE SHELL]` = shared shell/frame, `R5` = JSON persistence in `#region 5`).
- **Standalone — `04`, `05`, `10` (`Windows/`):** Zero coupling in `LumoraCore.cs` — safe to delete if unused.
- **Hooked — `07`, `08`, `09`:** Connected to `LumoraCore.cs` via `SECTION XX` hooks (`08` & `09` share `SidebarTipMode`).

**🇸🇦 قواعد سريعة:**
- **ابحث بـ `SECTION XX`:** لتتبع أي ميزة عبر `LumoraStyles.xaml` و`Core/0X_*.cs` و`LumoraCore.cs` (`[CORE SHELL]` للنواة المشتركة، و`R5` لحفظ JSON في `#region 5`).
- **وحدات مستقلة — `04`، `05`، `10` (`Windows/`):** لا تعتمد عليها `LumoraCore.cs` إطلاقًا — يمكن حذفها بأمان إن لم تستخدمها.
- **وحدات متصلة — `07`، `08`، `09`:** تتصل بـ `LumoraCore.cs` عبر خطافات `SECTION XX` (`08` و`09` يشتركان في `SidebarTipMode`).

```text
LumoraWpf/
├── LumoraStyles.xaml      # [CORE SHELL + SECTION 01–09] Styles, LumoraWindowStyle & LumoraFrame
├── Core/
│   ├── LumoraCore.cs      # [CORE SHELL] Engine, ConfigureDefaults, ConfigureWindow, LumoraFrame + [R5] JSON Persistence
│   ├── 01_Themes.cs       # [CORE] Themes & dynamic palettes
│   ├── 02_Localization.cs # [CORE] Bilingual RTL/LTR & ContextMenu RTL fix
│   ├── 03_TitleBar.cs     # [CORE] Custom TitleBar, WindowChrome, Snap Layouts & SysMenu
│   ├── 04_SystemTray.cs   # [OPTIONAL - Standalone] System Tray icon & Windows auto-start
│   ├── 05_Modals.cs       # [OPTIONAL - Standalone] ModalDialog clamping & corner resize
│   ├── 06_Controls.cs     # [CORE/OPT] Global control styles, DataGrid/Scroll helpers & SegmentedSwitch
│   ├── 07_FocusEngine.cs  # [OPTIONAL - Hooked] Modern Tab Focus ring & click-clear
│   ├── 08_ToolTips.cs     # [OPTIONAL - Hooked] ToolTips engine & SidebarTipMode
│   ├── 09_Sidebar.cs      # [OPTIONAL - Hooked] Animated Sidebar & SidebarHelper
│   └── 10_Dialogs.cs      # [OPTIONAL - Standalone] LumoraCore.ShowMsgBox & ShowReport helpers
├── Windows/               # [OPTIONAL - Standalone] Standalone MsgBox & ReportWindow
└── README.md              # Bilingual copy-paste guide (English & العربية)
```
