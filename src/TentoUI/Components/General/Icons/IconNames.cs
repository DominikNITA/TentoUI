using TentoUI.Extensibility;

namespace TentoUI;

/// <summary>
/// Specifies the rotation speed preset for spinning icons.
/// </summary>
[Since("1.0.1")]
public enum IconSpinSpeed
{
    /// <summary>Slow rotation speed.</summary>
    Slow,
    /// <summary>Default normal rotation speed.</summary>
    Normal,
    /// <summary>Fast rotation speed.</summary>
    Fast
}

/// <summary>
/// Canonical string constants for built-in Lucide icon identifiers.
/// </summary>
public static partial class IconNames
{
    /// <summary>Lucide "check" icon identifier.</summary>
    public const string Check = "check";
    /// <summary>Lucide "check-circle" icon identifier.</summary>
    public const string CheckCircle = "check-circle";
    /// <summary>Lucide "check-circle-2" icon identifier.</summary>
    public const string CheckCircle2 = "check-circle-2";
    /// <summary>Lucide "alert-circle" icon identifier.</summary>
    public const string AlertCircle = "alert-circle";
    /// <summary>Lucide "alert-triangle" icon identifier.</summary>
    public const string AlertTriangle = "alert-triangle";
    /// <summary>Lucide "info" icon identifier.</summary>
    public const string Info = "info";
    /// <summary>Lucide "x" icon identifier.</summary>
    public const string X = "x";
    /// <summary>Lucide "close" icon identifier.</summary>
    public const string Close = "close";
    /// <summary>Lucide "x-circle" icon identifier.</summary>
    public const string XCircle = "x-circle";
    /// <summary>Lucide "loader" icon identifier.</summary>
    public const string Loader = "loader";
    /// <summary>Lucide "loader-2" icon identifier.</summary>
    public const string Loader2 = "loader-2";
    /// <summary>Lucide "chevron-down" icon identifier.</summary>
    public const string ChevronDown = "chevron-down";
    /// <summary>Lucide "chevron-up" icon identifier.</summary>
    public const string ChevronUp = "chevron-up";
    /// <summary>Lucide "chevron-left" icon identifier.</summary>
    public const string ChevronLeft = "chevron-left";
    /// <summary>Lucide "chevron-right" icon identifier.</summary>
    public const string ChevronRight = "chevron-right";
    /// <summary>Lucide "arrow-left" icon identifier.</summary>
    public const string ArrowLeft = "arrow-left";
    /// <summary>Lucide "arrow-right" icon identifier.</summary>
    public const string ArrowRight = "arrow-right";
    /// <summary>Lucide "arrow-up" icon identifier.</summary>
    public const string ArrowUp = "arrow-up";
    /// <summary>Lucide "arrow-down" icon identifier.</summary>
    public const string ArrowDown = "arrow-down";
    /// <summary>Lucide "plus" icon identifier.</summary>
    public const string Plus = "plus";
    /// <summary>Lucide "minus" icon identifier.</summary>
    public const string Minus = "minus";
    /// <summary>Lucide "search" icon identifier.</summary>
    public const string Search = "search";
    /// <summary>Lucide "copy" icon identifier.</summary>
    public const string Copy = "copy";
    /// <summary>Lucide "edit" icon identifier.</summary>
    public const string Edit = "edit";
    /// <summary>Lucide "edit-2" icon identifier.</summary>
    public const string Edit2 = "edit-2";
    /// <summary>Lucide "trash" icon identifier.</summary>
    public const string Trash = "trash";
    /// <summary>Lucide "trash-2" icon identifier.</summary>
    public const string Trash2 = "trash-2";
    /// <summary>Lucide "external-link" icon identifier.</summary>
    public const string ExternalLink = "external-link";
    /// <summary>Lucide "link" icon identifier.</summary>
    public const string Link = "link";
    /// <summary>Lucide "filter" icon identifier.</summary>
    public const string Filter = "filter";
    /// <summary>Lucide "user" icon identifier.</summary>
    public const string User = "user";
    /// <summary>Lucide "calendar" icon identifier.</summary>
    public const string Calendar = "calendar";
    /// <summary>Lucide "clock" icon identifier.</summary>
    public const string Clock = "clock";
    /// <summary>Lucide "sun" icon identifier.</summary>
    public const string Sun = "sun";
    /// <summary>Lucide "moon" icon identifier.</summary>
    public const string Moon = "moon";
    /// <summary>Lucide "menu" icon identifier.</summary>
    public const string Menu = "menu";
    /// <summary>Lucide "eye" icon identifier.</summary>
    public const string Eye = "eye";
    /// <summary>Lucide "eye-off" icon identifier.</summary>
    public const string EyeOff = "eye-off";
    /// <summary>Lucide "refresh-cw" icon identifier.</summary>
    public const string RefreshCw = "refresh-cw";
    /// <summary>Lucide "help-circle" icon identifier.</summary>
    public const string HelpCircle = "help-circle";
    /// <summary>Lucide "star" icon identifier.</summary>
    public const string Star = "star";
    /// <summary>Lucide "star-half" icon identifier.</summary>
    public const string StarHalf = "star-half";
    /// <summary>Lucide "sparkles" icon identifier.</summary>
    public const string Sparkles = "sparkles";
    /// <summary>Lucide "upload" icon identifier.</summary>
    public const string Upload = "upload";
    /// <summary>Lucide "download" icon identifier.</summary>
    public const string Download = "download";
    /// <summary>Lucide "inbox" icon identifier.</summary>
    public const string Inbox = "inbox";
    /// <summary>Lucide "more-horizontal" icon identifier.</summary>
    public const string MoreHorizontal = "more-horizontal";
    /// <summary>Lucide "more-vertical" icon identifier.</summary>
    public const string MoreVertical = "more-vertical";
    /// <summary>Lucide "settings" icon identifier.</summary>
    public const string Settings = "settings";
    /// <summary>Lucide "bell" icon identifier.</summary>
    public const string Bell = "bell";
    /// <summary>Lucide "home" icon identifier.</summary>
    public const string Home = "home";
    /// <summary>Lucide "file" icon identifier.</summary>
    public const string File = "file";
    /// <summary>Lucide "folder" icon identifier.</summary>
    public const string Folder = "folder";
    /// <summary>Lucide "play" icon identifier.</summary>
    public const string Play = "play";
    /// <summary>Lucide "pause" icon identifier.</summary>
    public const string Pause = "pause";
    /// <summary>Lucide "music" icon identifier.</summary>
    public const string Music = "music";
    /// <summary>Lucide "rotate-ccw" icon identifier.</summary>
    public const string RotateCcw = "rotate-ccw";
    /// <summary>Lucide "rotate-cw" icon identifier.</summary>
    public const string RotateCw = "rotate-cw";
    /// <summary>Lucide "volume-x" icon identifier.</summary>
    public const string VolumeX = "volume-x";
    /// <summary>Lucide "volume-1" icon identifier.</summary>
    public const string Volume1 = "volume-1";
    /// <summary>Lucide "volume-2" icon identifier.</summary>
    public const string Volume2 = "volume-2";
    /// <summary>Lucide "square" icon identifier.</summary>
    public const string Square = "square";
    /// <summary>Lucide "building" icon identifier.</summary>
    public const string Building = "building";
    /// <summary>Lucide "lock" icon identifier.</summary>
    public const string Lock = "lock";
    /// <summary>Lucide "credit-card" icon identifier.</summary>
    public const string CreditCard = "credit-card";

    // Device & Hardware
    /// <summary>Lucide "smartphone" icon identifier.</summary>
    public const string Smartphone = "smartphone";
    /// <summary>Lucide "tablet" icon identifier.</summary>
    public const string Tablet = "tablet";
    /// <summary>Lucide "laptop" icon identifier.</summary>
    public const string Laptop = "laptop";
    /// <summary>Lucide "monitor" icon identifier.</summary>
    public const string Monitor = "monitor";
    /// <summary>Lucide "tv" icon identifier.</summary>
    public const string Tv = "tv";
    /// <summary>Lucide "printer" icon identifier.</summary>
    public const string Printer = "printer";
    /// <summary>Lucide "hard-drive" icon identifier.</summary>
    public const string HardDrive = "hard-drive";
    /// <summary>Lucide "cpu" icon identifier.</summary>
    public const string Cpu = "cpu";
    /// <summary>Lucide "server" icon identifier.</summary>
    public const string Server = "server";
    /// <summary>Lucide "database" icon identifier.</summary>
    public const string Database = "database";
    /// <summary>Lucide "wifi" icon identifier.</summary>
    public const string Wifi = "wifi";
    /// <summary>Lucide "wifi-off" icon identifier.</summary>
    public const string WifiOff = "wifi-off";
    /// <summary>Lucide "bluetooth" icon identifier.</summary>
    public const string Bluetooth = "bluetooth";
    /// <summary>Lucide "battery" icon identifier.</summary>
    public const string Battery = "battery";
    /// <summary>Lucide "battery-charging" icon identifier.</summary>
    public const string BatteryCharging = "battery-charging";

    // Actions & Productivity
    /// <summary>Lucide "save" icon identifier.</summary>
    public const string Save = "save";
    /// <summary>Lucide "bookmark" icon identifier.</summary>
    public const string Bookmark = "bookmark";
    /// <summary>Lucide "pin" icon identifier.</summary>
    public const string Pin = "pin";
    /// <summary>Lucide "send" icon identifier.</summary>
    public const string Send = "send";
    /// <summary>Lucide "share" icon identifier.</summary>
    public const string Share = "share";
    /// <summary>Lucide "share-2" icon identifier.</summary>
    public const string Share2 = "share-2";
    /// <summary>Lucide "terminal" icon identifier.</summary>
    public const string Terminal = "terminal";
    /// <summary>Lucide "code" icon identifier.</summary>
    public const string Code = "code";
    /// <summary>Lucide "code-2" icon identifier.</summary>
    public const string Code2 = "code-2";
    /// <summary>Lucide "layers" icon identifier.</summary>
    public const string Layers = "layers";
    /// <summary>Lucide "sliders" icon identifier.</summary>
    public const string Sliders = "sliders";
    /// <summary>Lucide "compass" icon identifier.</summary>
    public const string Compass = "compass";
    /// <summary>Lucide "map-pin" icon identifier.</summary>
    public const string MapPin = "map-pin";
    /// <summary>Lucide "navigation" icon identifier.</summary>
    public const string Navigation = "navigation";
    /// <summary>Lucide "crosshair" icon identifier.</summary>
    public const string Crosshair = "crosshair";
    /// <summary>Lucide "globe" icon identifier.</summary>
    public const string Globe = "globe";
    /// <summary>Lucide "maximize" icon identifier.</summary>
    public const string Maximize = "maximize";
    /// <summary>Lucide "minimize" icon identifier.</summary>
    public const string Minimize = "minimize";
    /// <summary>Lucide "maximize-2" icon identifier.</summary>
    public const string Maximize2 = "maximize-2";
    /// <summary>Lucide "minimize-2" icon identifier.</summary>
    public const string Minimize2 = "minimize-2";
    /// <summary>Lucide "zoom-in" icon identifier.</summary>
    public const string ZoomIn = "zoom-in";
    /// <summary>Lucide "zoom-out" icon identifier.</summary>
    public const string ZoomOut = "zoom-out";
    /// <summary>Lucide "history" icon identifier.</summary>
    public const string History = "history";
    /// <summary>Lucide "flag" icon identifier.</summary>
    public const string Flag = "flag";
    /// <summary>Lucide "tag" icon identifier.</summary>
    public const string Tag = "tag";
    /// <summary>Lucide "archive" icon identifier.</summary>
    public const string Archive = "archive";

    // Communication, Social & Media
    /// <summary>Lucide "mail" icon identifier.</summary>
    public const string Mail = "mail";
    /// <summary>Lucide "message-square" icon identifier.</summary>
    public const string MessageSquare = "message-square";
    /// <summary>Lucide "message-circle" icon identifier.</summary>
    public const string MessageCircle = "message-circle";
    /// <summary>Lucide "phone" icon identifier.</summary>
    public const string Phone = "phone";
    /// <summary>Lucide "phone-call" icon identifier.</summary>
    public const string PhoneCall = "phone-call";
    /// <summary>Lucide "phone-off" icon identifier.</summary>
    public const string PhoneOff = "phone-off";
    /// <summary>Lucide "video" icon identifier.</summary>
    public const string Video = "video";
    /// <summary>Lucide "video-off" icon identifier.</summary>
    public const string VideoOff = "video-off";
    /// <summary>Lucide "mic" icon identifier.</summary>
    public const string Mic = "mic";
    /// <summary>Lucide "mic-off" icon identifier.</summary>
    public const string MicOff = "mic-off";
    /// <summary>Lucide "camera" icon identifier.</summary>
    public const string Camera = "camera";
    /// <summary>Lucide "image" icon identifier.</summary>
    public const string Image = "image";
    /// <summary>Lucide "radio" icon identifier.</summary>
    public const string Radio = "radio";
    /// <summary>Lucide "headphones" icon identifier.</summary>
    public const string Headphones = "headphones";
    /// <summary>Lucide "thumbs-up" icon identifier.</summary>
    public const string ThumbsUp = "thumbs-up";
    /// <summary>Lucide "thumbs-down" icon identifier.</summary>
    public const string ThumbsDown = "thumbs-down";
    /// <summary>Lucide "heart" icon identifier.</summary>
    public const string Heart = "heart";
    /// <summary>Lucide "smile" icon identifier.</summary>
    public const string Smile = "smile";
    /// <summary>Lucide "frown" icon identifier.</summary>
    public const string Frown = "frown";

    // Commerce & Finance
    /// <summary>Lucide "shopping-cart" icon identifier.</summary>
    public const string ShoppingCart = "shopping-cart";
    /// <summary>Lucide "shopping-bag" icon identifier.</summary>
    public const string ShoppingBag = "shopping-bag";
    /// <summary>Lucide "dollar-sign" icon identifier.</summary>
    public const string DollarSign = "dollar-sign";
    /// <summary>Lucide "euro" icon identifier.</summary>
    public const string Euro = "euro";
    /// <summary>Lucide "wallet" icon identifier.</summary>
    public const string Wallet = "wallet";
    /// <summary>Lucide "receipt" icon identifier.</summary>
    public const string Receipt = "receipt";
    /// <summary>Lucide "trending-up" icon identifier.</summary>
    public const string TrendingUp = "trending-up";
    /// <summary>Lucide "trending-down" icon identifier.</summary>
    public const string TrendingDown = "trending-down";
    /// <summary>Lucide "bar-chart" icon identifier.</summary>
    public const string BarChart = "bar-chart";
    /// <summary>Lucide "bar-chart-2" icon identifier.</summary>
    public const string BarChart2 = "bar-chart-2";
    /// <summary>Lucide "pie-chart" icon identifier.</summary>
    public const string PieChart = "pie-chart";
    /// <summary>Lucide "activity" icon identifier.</summary>
    public const string Activity = "activity";

    // Security & User Management
    /// <summary>Lucide "shield" icon identifier.</summary>
    public const string Shield = "shield";
    /// <summary>Lucide "shield-check" icon identifier.</summary>
    public const string ShieldCheck = "shield-check";
    /// <summary>Lucide "shield-alert" icon identifier.</summary>
    public const string ShieldAlert = "shield-alert";
    /// <summary>Lucide "key" icon identifier.</summary>
    public const string Key = "key";
    /// <summary>Lucide "unlock" icon identifier.</summary>
    public const string Unlock = "unlock";
    /// <summary>Lucide "power" icon identifier.</summary>
    public const string Power = "power";
    /// <summary>Lucide "log-out" icon identifier.</summary>
    public const string LogOut = "log-out";
    /// <summary>Lucide "log-in" icon identifier.</summary>
    public const string LogIn = "log-in";
    /// <summary>Lucide "zap" icon identifier.</summary>
    public const string Zap = "zap";
    /// <summary>Lucide "flame" icon identifier.</summary>
    public const string Flame = "flame";
    /// <summary>Lucide "package" icon identifier.</summary>
    public const string Package = "package";
    /// <summary>Lucide "box" icon identifier.</summary>
    public const string Box = "box";
    /// <summary>Lucide "truck" icon identifier.</summary>
    public const string Truck = "truck";
    /// <summary>Lucide "users" icon identifier.</summary>
    public const string Users = "users";
    /// <summary>Lucide "user-plus" icon identifier.</summary>
    public const string UserPlus = "user-plus";
    /// <summary>Lucide "user-minus" icon identifier.</summary>
    public const string UserMinus = "user-minus";
    /// <summary>Lucide "user-check" icon identifier.</summary>
    public const string UserCheck = "user-check";
    /// <summary>Lucide "user-x" icon identifier.</summary>
    public const string UserX = "user-x";

    // Media Playback Controls
    /// <summary>Lucide "skip-back" icon identifier.</summary>
    public const string SkipBack = "skip-back";
    /// <summary>Lucide "skip-forward" icon identifier.</summary>
    public const string SkipForward = "skip-forward";
    /// <summary>Lucide "shuffle" icon identifier.</summary>
    public const string Shuffle = "shuffle";
    /// <summary>Lucide "repeat" icon identifier.</summary>
    public const string Repeat = "repeat";

    // Layout, Typography & Editor
    /// <summary>Lucide "type" icon identifier.</summary>
    public const string Type = "type";
    /// <summary>Lucide "grid" icon identifier.</summary>
    public const string Grid = "grid";
    /// <summary>Lucide "layout-grid" icon identifier.</summary>
    public const string LayoutGrid = "layout-grid";
    /// <summary>Lucide "columns" icon identifier.</summary>
    public const string Columns = "columns";
    /// <summary>Lucide "columns-2" icon identifier.</summary>
    public const string Columns2 = "columns-2";
    /// <summary>Lucide "columns-3" icon identifier.</summary>
    public const string Columns3 = "columns-3";
    /// <summary>Lucide "rows" icon identifier.</summary>
    public const string Rows = "rows";
    /// <summary>Lucide "panel-left" icon identifier.</summary>
    public const string PanelLeft = "panel-left";
    /// <summary>Lucide "panel-right" icon identifier.</summary>
    public const string PanelRight = "panel-right";
    /// <summary>Lucide "sliders-horizontal" icon identifier.</summary>
    public const string SlidersHorizontal = "sliders-horizontal";
    /// <summary>Lucide "folder-open" icon identifier.</summary>
    public const string FolderOpen = "folder-open";
    /// <summary>Lucide "file-code" icon identifier.</summary>
    public const string FileCode = "file-code";
    /// <summary>Lucide "wand-2" icon identifier.</summary>
    public const string Wand2 = "wand-2";
}
