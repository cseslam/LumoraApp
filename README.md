# LumoraApp & LumoraWpf

Open-source modern WPF UI & Shell framework (`LumoraWpf`) paired with an interactive desktop showcase (`LumoraApp`) built on `.NET 10` (`net10.0-windows`).

> **Live Documentation:** [lumora.scoped.workers.dev/lumoraapp-docs.html](https://lumora.scoped.workers.dev/lumoraapp-docs.html)  
> **Library Integration Guide (EN / AR):** [`LumoraWpf/README.md`](LumoraWpf/README.md)

---

## Highlights

- **10 Modular Sections (`LumoraWpf/`):** Dynamic Light/Dark/System themes, runtime Arabic/English (`RTL`/`LTR`) localization, custom `WindowChrome` TitleBar, System Tray & Windows startup, clamped `ModalDialog`, modern controls & rounded `DataGrid`, modern Tab focus engine, ToolTips, animated collapsible Sidebar, and standalone `MsgBox` & `ReportWindow` dialogs.
- **Interactive Showcase (`LumoraApp`):**
  - **Demo:** Live switching of themes, languages, caption button styles (`Classic` / `Rounded`), AppMenu modes, modals, inputs, and `DataGrid`.
  - **Sidebar:** Live customization of sidebar expand/collapse, tooltip arrow style, active pill/bar style, and 3-way `SegmentedSwitch` density preview.
  - **Architecture:** Visual breakdown of the 10 modular sections.
  - **Icons Gallery:** Searchable catalog of **141 vector Path/Geometry icons** with one-click Copy Data and Copy XAML.
  - **About:** MIT License viewer and attribution notice.
- **Zero External UI Dependencies:** Pure `.NET 10` WPF + built-in JSON persistence via `LumoraCore`.

## Quick Start

1. Clone or download this repository and open `LumoraApp.csproj` in Visual Studio (or run `dotnet run`).
2. To reuse the framework in your own WPF project, copy the [`LumoraWpf/`](LumoraWpf/) folder and follow the copy-paste steps in [`LumoraWpf/README.md`](LumoraWpf/README.md).

## License

Released under the [MIT License](LICENSE) — free for personal and commercial use with attribution to **Eslam Abdelaziz Elsayed Abdallah (Lumora)**.

---

## العربية (نبذة سريعة)

مكتبة وإطار عمل WPF عصري مفتوح المصدر (**`LumoraWpf`**) مرفق بتطبيق استعراض تفاعلي (**`LumoraApp`**) مبني على `.NET 10`:

- **10 وحدات معمارية متكاملة:** الثيمات الفاتحة والداكنة، التدويل الفوري (`RTL/LTR`)، شريط العنوان المخصص، أيقونة شريط المهام والإقلاع، نوافذ `ModalDialog` و`MsgBox` و`ReportWindow`، الشريط الجانبي المتحرك، ومحرك الفوكس والتلميحات.
- **معرض يضم 141 أيقونة متجهة:** بحث وتصنيف فوري ونسخ كود `Data` أو `XAML` بضغطة واحدة.
- **الدليل الكامل على الموقع:** [lumora.scoped.workers.dev/lumoraapp-docs.html](https://lumora.scoped.workers.dev/lumoraapp-docs.html)
- **دليل المطور لدمج المكتبة:** [`LumoraWpf/README.md`](LumoraWpf/README.md)
