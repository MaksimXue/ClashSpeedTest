using System.Windows;
using System.Windows.Media;

namespace ClashSpeedTest;

public sealed class ProxyInfo
{
    public required string Name { get; init; }
    public string Type { get; init; } = "";
    public string Now { get; init; } = "";
    public List<string> All { get; init; } = new();
}

public sealed class ClashState
{
    public Dictionary<string, ProxyInfo> Proxies { get; init; } = new(StringComparer.Ordinal);
    public int MixedPort { get; init; }
    public string ProxyUrl { get; init; } = "";
    public string Group { get; init; } = "";
    public string Mode { get; init; } = "";
}

public sealed class NodeResult : System.ComponentModel.INotifyPropertyChanged
{
    public required string Name { get; init; }
    public string Type { get; init; } = "";
    public string RankText { get; set; } = "—";
    public string DelayText { get; set; } = "—";
    public string SpeedText { get; set; } = "—";
    public string StatusText { get; set; } = "等待";
    public Brush StatusBg { get; set; } = Brush("#EAEEF2");
    public Brush StatusFg { get; set; } = Brush("#656D76");

    /// <summary>是否纳入本次检测（点击条目切换）。</summary>
    public bool IsSelected { get; set; } = true;

    /// <summary>左侧色条：绿色=要检测，灰色=不检测。</summary>
    public Brush SelectionBar { get; set; } = Brush("#1A7F37");

    /// <summary>根据 IsSelected 刷新左侧色条。</summary>
    public void RefreshSelectionBar()
    {
        SelectionBar = Brush(IsSelected ? "#1A7F37" : "#D0D7DE");
        Raise("SelectionBar");
    }
    public bool Ok { get; set; }
    public double Mbs { get; set; }
    public int DelayMs { get; set; }
    /// <summary>延迟 error（连不上），跳过下载，显示"重测"按钮。</summary>
    public bool ErrorOnly { get; set; }

    // ===== 操作按钮状态 =====
    /// <summary>使用按钮（检测成功时显示）。</summary>
    public Visibility UseVisibility { get; set; } = Visibility.Collapsed;
    /// <summary>使用按钮右侧的下拉按钮（检测成功且未展开重测时显示）。</summary>
    public Visibility DropdownVisibility { get; set; } = Visibility.Collapsed;
    /// <summary>失败节点的主位重测按钮（直接显示，不显示使用/下拉）。</summary>
    public Visibility FailedRetestVisibility { get; set; } = Visibility.Collapsed;
    /// <summary>下拉菜单是否展开（点击 ▾ 后弹出菜单）。</summary>
    public bool IsRetestMenuOpen { get; set; }
    public string RetestButtonText { get; set; } = "重测";
    public bool IsRetestEnabled { get; set; } = true;
    /// <summary>是否已进入重测插队队列（同一节点只入队一次）。</summary>
    public bool IsRetestQueued { get; private set; }

    public string UseButtonText { get; set; } = "使用";
    public bool IsUseEnabled { get; set; } = true;
    public bool IsCurrent { get; set; }

    /// <summary>尚未检测：隐藏全部操作按钮。</summary>
    public void ShowPending()
    {
        UseVisibility = Visibility.Collapsed;
        DropdownVisibility = Visibility.Collapsed;
        FailedRetestVisibility = Visibility.Collapsed;
        IsRetestMenuOpen = false;
        NotifyActions();
    }

    /// <summary>检测成功：显示「使用」+ 下拉按钮。</summary>
    public void ShowSuccess()
    {
        Ok = true;
        ErrorOnly = false;
        UseVisibility = Visibility.Visible;
        DropdownVisibility = Visibility.Visible;
        FailedRetestVisibility = Visibility.Collapsed;
        IsRetestMenuOpen = false;
        NotifyActions();
    }

    /// <summary>检测失败：只显示「重测」，不显示使用与下拉。</summary>
    public void ShowFailed()
    {
        Ok = false;
        ErrorOnly = true;
        UseVisibility = Visibility.Collapsed;
        DropdownVisibility = Visibility.Collapsed;
        FailedRetestVisibility = Visibility.Visible;
        IsRetestMenuOpen = false;
        NotifyActions();
    }

    /// <summary>点击下拉按钮：切换弹出菜单。</summary>
    public void ToggleRetestMenu()
    {
        if (UseVisibility != Visibility.Visible) return;
        IsRetestMenuOpen = !IsRetestMenuOpen;
        NotifyActions();
    }

    /// <summary>关闭下拉菜单（选中菜单项 / 入队后调用）。</summary>
    public void CloseRetestMenu()
    {
        if (!IsRetestMenuOpen) return;
        IsRetestMenuOpen = false;
        NotifyActions();
    }

    /// <summary>标记/取消重测排队状态，仅改按钮文字与可用性，不改变当前按钮可见性组合。</summary>
    public void SetRetestQueued(bool queued)
    {
        IsRetestQueued = queued;
        RetestButtonText = queued ? "已排队" : "重测";
        IsRetestEnabled = !queued;
        NotifyActions();
    }

    private void NotifyActions()
    {
        foreach (var p in new[] { "UseVisibility", "DropdownVisibility", "FailedRetestVisibility",
                                  "IsRetestMenuOpen", "RetestButtonText",
                                  "IsRetestEnabled", "IsRetestQueued", "RetestVisibility" })
            Raise(p);
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    private void Raise(string n) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(n));
    public void NotifyAll()
    {
        foreach (var p in new[] { "RankText", "DelayText", "SpeedText", "StatusText",
                                  "StatusBg", "StatusFg", "SelectionBar",
                                  "UseVisibility", "DropdownVisibility",
                                  "FailedRetestVisibility", "IsRetestMenuOpen",
                                  "RetestButtonText", "IsRetestEnabled", "IsRetestQueued",
                                  "UseButtonText", "IsUseEnabled", "IsCurrent" })
            Raise(p);
    }

    private static Brush Brush(string hex) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
}

public sealed class TestOptions
{
    public int Seconds { get; set; } = 10;
    public double MaxMb { get; set; } = 30;
    public string Filter { get; set; } = "";
    public string Url { get; set; } = "https://speed.cloudflare.com/__down?bytes=52428800";
    public bool DelayOnly { get; set; }
    public string DelayUrl { get; set; } = "http://www.gstatic.com/generate_204";
}
