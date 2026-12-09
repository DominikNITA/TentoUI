namespace TentoUI;

/// <summary>Sticks child content to the viewport when scrolling past a top or bottom offset.</summary>
public partial class Affix { }

/// <summary>Displays an inline feedback banner for informational, success, warning, or error messages.</summary>
public partial class Alert { }

/// <summary>Provides scroll-spy anchor navigation linking to sections on the page.</summary>
public partial class Anchor { }

/// <summary>Represents an individual target link inside an <see cref="Anchor"/> navigation list.</summary>
public partial class AnchorLink { }

/// <summary>Renders an accessible audio playback widget with play/pause, seek scrubber, volume, skip, and playback speed controls.</summary>
public partial class AudioPlayer { }

/// <summary>Provides a text input with real-time filtered suggestion dropdown and keyboard navigation.</summary>
public partial class AutoComplete { }

/// <summary>Displays a user profile image, initials, or icon inside a circular or square badge.</summary>
public partial class Avatar { }

/// <summary>Displays a horizontally overlapping stack of <see cref="Avatar"/> components with optional overflow count.</summary>
public partial class AvatarGroup { }

/// <summary>Provides an interactive profile picture uploader with framing, zoom, rotation, and data-URI preview.</summary>
public partial class AvatarUpload { }

/// <summary>Renders a floating button that smoothly scrolls the viewport back to the top.</summary>
public partial class BackTop { }

/// <summary>Displays a numeric count or status dot indicator attached to content or standalone.</summary>
public partial class Badge { }

/// <summary>Wraps content with a corner ribbon banner badge.</summary>
public partial class BadgeRibbon { }

/// <summary>Displays a hierarchical navigation trail indicating the current page location.</summary>
public partial class Breadcrumb { }

/// <summary>Represents a single clickable or current step within a <see cref="Breadcrumb"/>.</summary>
public partial class BreadcrumbItem { }

/// <summary>Renders an interactive action button or anchor styled with TentoUI semantic variants, sizes, shapes, icons, and loading states.</summary>
public partial class Button { }

/// <summary>Displays a full-size interactive monthly calendar supporting localized dates and custom cell templates.</summary>
public partial class Calendar { }

/// <summary>Renders a structured surface container with optional header title, extra actions, cover media, and body content.</summary>
public partial class Card { }

/// <summary>Renders an interactive grid cell inside a <see cref="Card"/> container.</summary>
public partial class CardGrid { }

/// <summary>Displays structured avatar, title, and description metadata inside a <see cref="Card"/>.</summary>
public partial class CardMeta { }

/// <summary>Displays a sliding content carousel with autoplay, navigation arrows, and pagination indicators.</summary>
public partial class Carousel { }

/// <summary>Represents a single slide panel registered inside a <see cref="Carousel"/>.</summary>
public partial class CarouselPanel { }

/// <summary>Provides a multi-level hierarchical cascading dropdown selector.</summary>
public partial class Cascader { }

/// <summary>Displays a conversational chat message bubble with author metadata, reasoning steps, typing/streaming states, and feedback actions.</summary>
public partial class ChatBubble { }

/// <summary>Renders an interactive toggleable tag chip supporting checked state binding.</summary>
public partial class CheckableTag { }

/// <summary>Renders a form checkbox control supporting checked, indeterminate, disabled, and validation states.</summary>
public partial class Checkbox { }

/// <summary>Renders a grouped collection of checkboxes bound to a multi-value selection.</summary>
/// <typeparam name="TValue">The item or value type bound to the CheckboxGroup component.</typeparam>
public partial class CheckboxGroup<TValue> { }

/// <summary>Displays syntax-highlighted source code with line numbers, line highlighting, collapse toggle, and clipboard copy button.</summary>
public partial class CodeBlock { }

/// <summary>Represents a responsive column within a 24-column <see cref="Row"/> grid layout.</summary>
public partial class Col { }

/// <summary>Renders an accordion container of expandable and collapsible content panels.</summary>
public partial class Collapse { }

/// <summary>Represents an individual collapsible section inside a <see cref="Collapse"/> container.</summary>
public partial class CollapsePanel { }

/// <summary>Provides a color selector combining a swatch trigger, preset palette, native color picker, and hex text input.</summary>
public partial class ColorPicker { }

/// <summary>Displays a spotlight-style keyboard command menu with live search filtering, grouped items, and keyboard navigation.</summary>
public partial class CommandPalette { }

/// <summary>Represents the primary main content area inside a <see cref="Layout"/> shell.</summary>
public partial class Content { }

/// <summary>Displays a floating menu triggered by right-click or keyboard context action on its child content.</summary>
public partial class ContextMenu { }

/// <summary>Renders a one-click clipboard copy button with transient copied confirmation feedback.</summary>
public partial class CopyButton { }

/// <summary>Provides a visual 5-field cron schedule expression editor with human-readable schedule previews.</summary>
public partial class CronBuilder { }

/// <summary>Displays a high-performance virtualized data grid backed by <see cref="Table{TItem}"/>.</summary>
/// <typeparam name="TItem">The item or value type bound to the DataGridVirtual component.</typeparam>
public partial class DataGridVirtual<TItem> { }

/// <summary>Provides an accessible date (and optional time) input with a localized calendar popup supporting <c>DateTime?</c> and <c>DateOnly?</c>.</summary>
/// <typeparam name="TValue">The item or value type bound to the DatePicker component.</typeparam>
public partial class DatePicker<TValue> { }

/// <summary>Provides a start and end date range selector with quick range presets and localized calendar highlighting.</summary>
/// <typeparam name="TValue">The item or value type bound to the DateRangePicker component.</typeparam>
public partial class DateRangePicker<TValue> { }

/// <summary>Displays a structured key-value summary list for read-only entity details.</summary>
public partial class Descriptions { }

/// <summary>Represents a labeled field entry inside a <see cref="Descriptions"/> container.</summary>
public partial class DescriptionsItem { }

/// <summary>Displays a side-by-side or unified line-by-line text diff comparison with added and removed counters.</summary>
public partial class DiffViewer { }

/// <summary>Renders a horizontal or vertical visual separator line with optional embedded label text.</summary>
public partial class Divider { }

/// <summary>Displays a slide-over side panel overlay with focus trapping, Escape dismissal, and customizable placement.</summary>
public partial class Drawer { }

/// <summary>Displays a contextual overlay menu triggered by click or hover on its anchor element.</summary>
public partial class Dropdown { }

/// <summary>Displays a placeholder empty-state illustration and message when no data is available.</summary>
public partial class Empty { }

/// <summary>Provides a rich drag-and-drop file upload dropzone with image thumbnails, size validation, and file list management.</summary>
public partial class FileDropzone { }

/// <summary>Provides a multi-rule query filter builder with AND/OR logic and <see cref="Table{TItem}"/> integration.</summary>
public partial class FilterBuilder { }

/// <summary>Renders a declarative flexbox layout container with configurable direction, wrap, alignment, justification, and gap.</summary>
public partial class Flex { }

/// <summary>Renders a floating action button (FAB) for quick primary or secondary page actions.</summary>
public partial class FloatButton { }

/// <summary>Groups multiple <see cref="FloatButton"/> actions into a stacked or expandable corner trigger.</summary>
public partial class FloatButtonGroup { }

/// <summary>Represents the bottom footer section inside a <see cref="Layout"/> shell.</summary>
public partial class Footer { }

/// <summary>Wraps Blazor form validation and layout cascading (<c>Vertical</c>, <c>Horizontal</c>, <c>Inline</c>) for TentoUI inputs.</summary>
public partial class Form { }

/// <summary>Renders a labeled form field wrapper with required indicators, help text, and validation error messaging.</summary>
public partial class FormItem { }

/// <summary>Provides a multi-step guided workflow container with step indicators, async validation hooks, and navigation controls.</summary>
public partial class FormWizard { }

/// <summary>Displays a radial meter gauge visualizing a numeric value within a defined range.</summary>
public partial class Gauge { }

/// <summary>Represents the top header bar inside a <see cref="Layout"/> shell.</summary>
public partial class Header { }

/// <summary>Listens for a configured keyboard shortcut combination and invokes a callback when triggered.</summary>
public partial class HotkeyListener { }

/// <summary>Renders a scalable inline Lucide SVG icon from the built-in or registered icon pack.</summary>
public partial class Icon { }

/// <summary>Displays an image with fallback handling and optional full-screen lightbox preview.</summary>
public partial class Image { }

/// <summary>Groups multiple <see cref="Image"/> components into a navigable lightbox gallery.</summary>
public partial class ImagePreviewGroup { }

/// <summary>Renders a single-line text, password, or search input with prefix/suffix slots, clear button, and variant styling.</summary>
public partial class Input { }

/// <summary>Renders a numeric input with increment/decrement steppers, range bounds, and formatting.</summary>
/// <typeparam name="TValue">The item or value type bound to the InputNumber component.</typeparam>
public partial class InputNumber<TValue> { }

/// <summary>Displays a multi-column drag-and-drop Kanban task board with customizable card templates.</summary>
/// <typeparam name="TItem">The item or value type bound to the KanbanBoard component.</typeparam>
public partial class KanbanBoard<TItem> { }

/// <summary>Renders tactile keyboard shortcut keycap badges.</summary>
public partial class Kbd { }

/// <summary>Provides a structural page shell organizing <see cref="Header"/>, <see cref="Sider"/>, <see cref="Content"/>, and <see cref="Footer"/>.</summary>
public partial class Layout { }

/// <summary>Renders a styled typography hyperlink.</summary>
public partial class Link { }

/// <summary>Represents a single row entry within a <see cref="ListView{TItem}"/>.</summary>
public partial class ListItem { }

/// <summary>Displays structured avatar, title, and description metadata inside a <see cref="ListItem"/>.</summary>
public partial class ListItemMeta { }

/// <summary>Displays a structured vertical or grid list of items with optional header, footer, pagination, and templates.</summary>
/// <typeparam name="TItem">The item or value type bound to the ListView component.</typeparam>
public partial class ListView<TItem> { }

/// <summary>Provides a Markdown authoring editor with formatting toolbar, XSS-safe live preview, split mode, and counters.</summary>
public partial class MarkdownEditor { }

/// <summary>Renders a responsive multi-column masonry layout container.</summary>
public partial class Masonry { }

/// <summary>Provides a text input supporting trigger-based mention suggestions (such as <c>@</c> or <c>#</c>).</summary>
public partial class Mentions { }

/// <summary>Renders a horizontal, vertical, or inline navigation menu with light/dark themes and keyboard navigation.</summary>
public partial class Menu { }

/// <summary>Renders a visual separator line between items in a <see cref="Menu"/>.</summary>
public partial class MenuDivider { }

/// <summary>Groups related <see cref="MenuItem"/> entries under a section heading inside a <see cref="Menu"/>.</summary>
public partial class MenuGroup { }

/// <summary>Represents a selectable navigation entry inside a <see cref="Menu"/>.</summary>
public partial class MenuItem { }

/// <summary>Root host component that subscribes to <see cref="IMessageService"/> and renders active toast messages.</summary>
public partial class MessageHost { }

/// <summary>Displays a segmented horizontal meter bar comparing proportional values with a legend.</summary>
public partial class MeterGroup { }

/// <summary>Displays an accessible dialog overlay with focus trapping, scroll locking, Escape dismissal, and customizable footer.</summary>
public partial class Modal { }

/// <summary>Root host component that subscribes to <see cref="IModalService"/> and renders active imperative confirmation and component modals.</summary>
public partial class ModalHost { }

/// <summary>Root host component that subscribes to <see cref="INotificationService"/> and renders active corner notifications.</summary>
public partial class NotificationHost { }

/// <summary>Renders a segmented one-time verification code input with paste handling, masking, and completion callback.</summary>
public partial class OTPInput { }

/// <summary>Displays a structured page header with title, subtitle, back button, breadcrumb, tags, and action slots.</summary>
public partial class PageHeader { }

/// <summary>Displays a standalone pagination bar with page size changer, quick jumper, and smart ellipsis windowing.</summary>
public partial class Pagination { }

/// <summary>Renders a typography paragraph block supporting ellipsis truncation, copyable text, and inline editing.</summary>
public partial class Paragraph { }

/// <summary>Displays an inline confirmation popover anchored to a trigger element before executing an action.</summary>
public partial class Popconfirm { }

/// <summary>Displays a rich floating content card anchored to a trigger element on click or hover.</summary>
public partial class Popover { }

/// <summary>Displays a linear or circular progress bar indicator with semantic status styling.</summary>
public partial class Progress { }

/// <summary>Provides an AI copilot prompt composer with suggestion chips, Enter submission, and loading/stop controls.</summary>
public partial class PromptInput { }

/// <summary>Generates and renders a crisp inline SVG QR code with optional center icon, error correction, and status overlays.</summary>
public partial class QRCode { }

/// <summary>Renders a single radio button option within a <see cref="RadioGroup{TValue}"/>.</summary>
/// <typeparam name="TValue">The item or value type bound to the Radio component.</typeparam>
public partial class Radio<TValue> { }

/// <summary>Renders a mutually exclusive group of radio buttons or segmented button toggles.</summary>
/// <typeparam name="TValue">The item or value type bound to the RadioGroup component.</typeparam>
public partial class RadioGroup<TValue> { }

/// <summary>Provides a star rating selector supporting half-star increments, tooltips, custom characters, and clearable values.</summary>
public partial class Rate { }

/// <summary>Displays a full-area operation outcome feedback block for success, info, warning, or error states.</summary>
public partial class Result { }

/// <summary>Represents a 24-column responsive flexbox grid row containing <see cref="Col"/> elements.</summary>
public partial class Row { }

/// <summary>Renders a text input paired with a search trigger button and Enter-key search callback.</summary>
public partial class SearchInput { }

/// <summary>Displays a segmented option control for switching between mutually exclusive views or values.</summary>
/// <typeparam name="TValue">The item or value type bound to the Segmented component.</typeparam>
public partial class Segmented<TValue> { }

/// <summary>Represents a declarative option registered inside a <see cref="Segmented{TValue}"/> control.</summary>
/// <typeparam name="TValue">The item or value type bound to the SegmentedItem component.</typeparam>
public partial class SegmentedItem<TValue> { }

/// <summary>Provides a single- or multi-selection dropdown combobox with search filtering, tags, and keyboard navigation.</summary>
/// <typeparam name="TValue">The item or value type bound to the Select component.</typeparam>
/// <typeparam name="TItem">The item or value type bound to the Select component.</typeparam>
public partial class Select<TValue, TItem> { }

/// <summary>Represents a collapsible sidebar panel inside a <see cref="Layout"/> shell.</summary>
public partial class Sider { }

/// <summary>Provides a vector SVG digital signature capture pad supporting mouse, touch, pen, undo, and data-URI export.</summary>
public partial class SignaturePad { }

/// <summary>Displays animated placeholder loading shapes mimicking page content while data loads.</summary>
public partial class Skeleton { }

/// <summary>Provides a numeric range slider input with step increments, tick marks, and formatted value readout.</summary>
public partial class Slider { }

/// <summary>Arranges child elements with consistent horizontal or vertical spacing and optional wrapping.</summary>
public partial class Space { }

/// <summary>Joins adjacent controls into a seamless compact group with collapsed inner borders and radii.</summary>
public partial class SpaceCompact { }

/// <summary>Displays a compact inline SVG sparkline chart visualizing numeric trends.</summary>
public partial class Sparkline { }

/// <summary>Displays an animated loading spinner standalone or overlaid on content.</summary>
public partial class Spin { }

/// <summary>Provides a resizable multi-pane split layout supporting horizontal or vertical orientation and keyboard adjustment.</summary>
public partial class Splitter { }

/// <summary>Represents an individual resizable pane inside a <see cref="Splitter"/>.</summary>
public partial class SplitterPanel { }

/// <summary>Displays a formatted numeric KPI metric with title, prefix/suffix affixes, and precision.</summary>
public partial class Statistic { }

/// <summary>Displays a live ticking countdown timer formatted to a target timestamp.</summary>
public partial class StatisticCountdown { }

/// <summary>Represents an individual step item rendered inside a <see cref="Steps"/> indicator.</summary>
public partial class Step { }

/// <summary>Provides a multi-step validated form container supporting per-step <c>EditForm</c> validation and ghost mode.</summary>
/// <typeparam name="TModel">The item or value type bound to the StepperForm component.</typeparam>
public partial class StepperForm<TModel> { }

/// <summary>Represents a single validated form step registered inside a <see cref="StepperForm{TModel}"/>.</summary>
public partial class StepperFormStep { }

/// <summary>Displays a horizontal or vertical progress step indicator with clickable navigation.</summary>
public partial class Steps { }

/// <summary>Represents an expandable nested submenu container inside a <see cref="Menu"/>.</summary>
public partial class SubMenu { }

/// <summary>Renders an accessible on/off toggle switch with optional loading spinner and inner state labels.</summary>
public partial class Switch { }

/// <summary>Represents a declarative tab header and content pane registered inside a <see cref="Tabs"/> component.</summary>
public partial class TabPane { }

/// <summary>Displays a tabbed interface supporting line, card, and editable closable tab variants with keyboard navigation.</summary>
public partial class Tabs { }

/// <summary>Displays a compact categorization label or status pill with semantic colors and optional close action.</summary>
public partial class Tag { }

/// <summary>Cascades global <see cref="TentoTheme"/>, dark mode, component size, direction, density, input variant, and locale tokens to descendant components.</summary>
public partial class TentoConfigProvider { }

/// <summary>Cascades a <see cref="TentoLocaleOptions"/> dictionary (merging partial overrides with any parent locale) to descendant components.</summary>
public partial class TentoLocale { }

/// <summary>Renders inline typography text with semantic styles, code/keyboard styling, copyable, and editable behaviors.</summary>
public partial class Text { }

/// <summary>Renders a multi-line text area input with optional auto-resize and character count display.</summary>
public partial class TextArea { }

/// <summary>Displays a vertical chronological timeline of events.</summary>
public partial class Timeline { }

/// <summary>Represents a single event entry within a <see cref="Timeline"/>.</summary>
public partial class TimelineItem { }

/// <summary>Provides a time-of-day selector with hour, minute, and optional second columns plus a quick Now action.</summary>
public partial class TimePicker { }

/// <summary>Provides a dual-column start and end time range selector with configurable intervals and presets.</summary>
public partial class TimeRangePicker { }

/// <summary>Renders a semantic heading element (<c>h1</c>–<c>h5</c>) with consistent typography styling.</summary>
public partial class Title { }

/// <summary>Displays a brief informational popup label when hovering or focusing its child trigger.</summary>
public partial class Tooltip { }

/// <summary>Displays a guided multi-step interactive walkthrough spotlighting target DOM elements.</summary>
public partial class Tour { }

/// <summary>Represents an individual spotlight step registered inside a <see cref="Tour"/>.</summary>
public partial class TourStep { }

/// <summary>Provides a dual-list shuttle control for moving items between source and target collections.</summary>
public partial class Transfer { }

/// <summary>Displays a hierarchical tree view supporting node selection, checkboxes, search filtering, and expand/collapse.</summary>
public partial class Tree { }

/// <summary>Represents a declarative node item inside a <see cref="Tree"/>.</summary>
public partial class TreeNode { }

/// <summary>Provides a dropdown selector combining a combobox trigger with an embedded searchable tree view.</summary>
public partial class TreeSelect { }

/// <summary>Provides a file picker and drag-and-drop uploader wrapping Blazor <c>InputFile</c> with file list management.</summary>
public partial class Upload { }

/// <summary>Renders an interactive audio voice-note waveform player and recording indicator.</summary>
public partial class Voiceform { }

/// <summary>Overlays a repeating text watermark pattern across its child content container.</summary>
public partial class Watermark { }

/// <summary>Represents an individual step registered inside a <see cref="FormWizard"/>.</summary>
public partial class WizardStep { }

