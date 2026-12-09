using Avalonia;
using Avalonia.Controls;
using Avalonia.Automation;
using Avalonia.Input;
using Projektanker.Icons.Avalonia;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace SubtitleEdit.Plugins.KoreanSpellCheck;

public partial class DictionaryWindow : Window
{
    private readonly UiStrings _strings;
    private readonly IReadOnlyList<DictionaryEntry> _defaults;
    private readonly List<DictionaryEntry> _entries;
    private readonly DictionarySettings _original;
    private readonly HashSet<DictionaryKey> _disabledDefaults;
    private IReadOnlyList<DictionaryEntry> VisibleEntries => _showDefaults ? _defaults : _entries;
    private bool _showDefaults = true;
    private bool _refreshing;
    private bool _allowClose;
    private DictionaryAction _action = DictionaryAction.Replace;
    private IssueKind _kind = IssueKind.Spelling;
    private int _editing = -1;
    private bool Ko => _strings.IsKorean;
    private string T(string ko, string en) => Ko ? ko : en;
    public DictionaryWindow() : this(UiStrings.For("ko"), [], new([], []), null) { }
    internal DictionaryWindow(UiStrings strings, IReadOnlyList<DictionaryEntry> defaults, DictionarySettings settings, PreviewWindow? owner,
        string? exclusionTarget = null)
    {
        _strings = strings;
        _defaults = defaults;
        _original = settings;
        _entries = [.. settings.Custom];
        _disabledDefaults = [.. settings.DisabledDefaults];
        InitializeComponent();
        if (owner is not null)
        {
            Background = owner.Background;
            foreach (var key in new[] { "ReviewSurface", "ReviewBorder", "ReviewFieldBorder", "ReviewButton", "ReviewHover", "ReviewAccent", "ReviewAccentSoft", "ReviewOnAccent", "ReviewSelected", "ReviewMuted", "ReviewRowHover",
                "ReviewCheckBorder", "ReviewCheckHoverBorder", "ReviewCheckFill", "ReviewCheckMark" })
                Resources[key] = owner.Resources[key];
        }
        Title = T("교정 사전", "Correction dictionary");
        DefaultsTab.Content = T("기본 사전", "Built-in");
        CustomTab.Content = T("사용자 지정", "Custom");
        SetIconButton(NewButton, "mdi-plus", T("새 항목", "New"));
        ActionLabel.Text = T("작업 유형", "Action"); ExcludeButton.Content = T("제외", "Exclude"); ReplaceButton.Content = T("대체", "Replace");
        TargetLabel.Text = T("대상 표현", "Expression"); ReplacementLabel.Text = T("대체 표현", "Replacement");
        KindLabel.Text = T("교정 유형", "Correction type"); SpellingButton.Content = strings.SpellingKind; SpacingButton.Content = strings.SpacingKind; OtherButton.Content = strings.OtherKind;
        ReasonLabel.Text = T("제안 사유 (선택)", "Suggestion reason (optional)"); SaveEntryButton.Content = T("항목 저장", "Save entry");
        CancelButton.Content = strings.Cancel;
        DoneButton.Content = T("저장", "Save");
        DiscardMessage.Text = T("교정 사전의 변경 사항을 저장하지 않고 닫을까요?", "Close without saving dictionary changes?");
        KeepEditingButton.Content = strings.Cancel;
        DiscardButton.Content = T("저장 안 함", "Discard changes");
        Entries.ItemTemplate = new FuncDataTemplate<DictionaryEntry>((entry, _) => entry is null ? null : BuildEntry(entry));
        if (exclusionTarget is null)
            Refresh(_defaults.Count > 0 ? 0 : -1);
        else
        {
            _showDefaults = false;
            Refresh();
            _action = DictionaryAction.Exclude;
            Target.Text = exclusionTarget;
            UpdateButtons();
            Opened += (_, _) =>
            {
                Target.Focus();
                Target.CaretIndex = Target.Text?.Length ?? 0;
            };
        }
    }

    private static void SetIconButton(Button button, string icon, string label)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        panel.Children.Add(new Icon { Value = icon, FontSize = 16, VerticalAlignment = VerticalAlignment.Center });
        panel.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
        button.Content = panel;
        AutomationProperties.SetName(button, label);
    }

    private Control BuildEntry(DictionaryEntry entry)
    {
        var isDefault = _showDefaults;
        var label = entry.Action == DictionaryAction.Exclude ? entry.Target : $"{entry.Target} → {entry.Replacement}";
        var check = new CheckBox
        {
            IsChecked = isDefault ? !_disabledDefaults.Contains(entry.Key) : entry.Enabled,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(5, 0, 0, 0),
        };
        check.Classes.Add("review-check");
        AutomationProperties.SetName(check, label);
        check.Click += (_, _) =>
        {
            var enabled = check.IsChecked == true;
            if (isDefault)
            {
                if (enabled) _disabledDefaults.Remove(entry.Key);
                else _disabledDefaults.Add(entry.Key);
            }
            else
            {
                var index = _entries.FindIndex(item => item.Key == entry.Key);
                if (index >= 0) _entries[index] = _entries[index] with { Enabled = enabled };
            }
            UpdateButtons();
        };

        var panel = new StackPanel { Margin = new Thickness(5, 9, 12, 9), Spacing = 3 };
        panel.Children.Add(new TextBlock { Text = label, TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = FontWeight.SemiBold });
        panel.Children.Add(new TextBlock
        {
            Text = entry.Action == DictionaryAction.Exclude ? T("제외", "Exclude") : $"{T("대체", "Replace")} · {KindName(entry.Kind)}",
            FontSize = 12,
            Foreground = (IBrush?)Resources["ReviewMuted"],
        });
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        Grid.SetColumn(panel, 1);
        row.Children.Add(check);
        row.Children.Add(panel);
        if (!isDefault)
        {
            var delete = new Button
            {
                Content = new Icon { Value = "mdi-delete-outline", FontSize = 16 },
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0),
            };
            delete.Classes.Add("row-delete");
            var deleteLabel = T($"{label} 삭제", $"Delete {label}");
            AutomationProperties.SetName(delete, deleteLabel);
            ToolTip.SetTip(delete, T("삭제", "Delete"));
            delete.Click += (_, _) => DeleteEntry(entry);
            Grid.SetColumn(delete, 2);
            row.Children.Add(delete);
        }
        return new Border { BorderBrush = (IBrush?)Resources["ReviewBorder"], BorderThickness = new Thickness(0, 0, 0, 1), Child = row };
    }

    private string KindName(IssueKind kind) => kind switch { IssueKind.Spelling => _strings.SpellingKind, IssueKind.Spacing => _strings.SpacingKind, _ => _strings.OtherKind };
    private void Refresh(int selected = -1)
    {
        _refreshing = true;
        Entries.ItemsSource = VisibleEntries.ToArray();
        Entries.SelectedIndex = selected;
        _refreshing = false;
        LoadEditor(selected);
    }

    private void LoadEditor(int index)
    {
        _editing = index;
        var entry = index >= 0 ? VisibleEntries[index] : new DictionaryEntry(DictionaryAction.Replace, "");
        Target.Text = entry.Target;
        Replacement.Text = entry.Replacement;
        Reason.Text = entry.Reason;
        _action = entry.Action;
        _kind = entry.Kind;
        Error.Text = "";
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        DefaultsTab.Classes.Set("active", _showDefaults);
        CustomTab.Classes.Set("active", !_showDefaults);
        NewButton.IsVisible = !_showDefaults;
        Editor.IsVisible = !_showDefaults || _editing >= 0;
        Editor.IsEnabled = !_showDefaults;
        SaveEntryButton.IsVisible = !_showDefaults;
        UpdateRuleToggle();
        ExcludeButton.Classes.Set("active", _action == DictionaryAction.Exclude);
        ReplaceButton.Classes.Set("active", _action == DictionaryAction.Replace);
        SpellingButton.Classes.Set("active", _kind == IssueKind.Spelling);
        SpacingButton.Classes.Set("active", _kind == IssueKind.Spacing);
        OtherButton.Classes.Set("active", _kind == IssueKind.Other);
        ReplacementFields.IsVisible = _action == DictionaryAction.Replace;
    }

    private void OnSelect(object? sender, SelectionChangedEventArgs e)
    {
        if (_refreshing) return;
        var selected = Entries.SelectedIndex;
        var hadDraft = DraftChanged;
        if (!StageEntry())
        {
            _refreshing = true;
            Entries.SelectedIndex = _editing;
            _refreshing = false;
            return;
        }
        if (hadDraft) Refresh(selected);
        else LoadEditor(selected);
    }

    private void OnDefaults(object? s, RoutedEventArgs e) => SwitchTab(true);
    private void OnCustom(object? s, RoutedEventArgs e) => SwitchTab(false);

    private void SwitchTab(bool defaults)
    {
        if (_showDefaults == defaults || !StageEntry()) return;
        _showDefaults = defaults;
        Refresh(VisibleEntries.Count > 0 ? 0 : -1);
    }

    private void OnNew(object? s, RoutedEventArgs e)
    {
        if (!StageEntry()) return;
        Refresh();
        Target.Focus();
    }

    private void DeleteEntry(DictionaryEntry entry)
    {
        if (_showDefaults) return;
        var index = _entries.FindIndex(item => item.Key == entry.Key);
        if (index < 0) return;
        var deletingEdited = index == _editing;
        if (!deletingEdited && !StageEntry()) return;
        _entries.RemoveAt(index);
        var selected = deletingEdited ? Math.Min(index, _entries.Count - 1) : _editing > index ? _editing - 1 : _editing;
        Refresh(selected);
    }

    private int CheckedRules => _defaults.Count(entry => !_disabledDefaults.Contains(entry.Key)) +
        _entries.Count(entry => entry.Enabled);

    private int TotalRules => _defaults.Count + _entries.Count;

    private void UpdateRuleToggle()
    {
        var checkedRules = CheckedRules;
        var activeRules = CorrectionDictionary.EnabledEntries(_defaults, new(_entries, _disabledDefaults)).Count;
        UseRules.IsEnabled = TotalRules > 0;
        UseRules.IsChecked = checkedRules == 0 ? false : checkedRules == TotalRules ? true : null;
        var label = T($"{activeRules:N0}개 규칙 사용",
            activeRules == 1 ? "1 rule in use" : $"{activeRules:N0} rules in use");
        UseRules.Content = label;
        AutomationProperties.SetName(UseRules, label);
    }

    private void OnToggleRules(object? s, RoutedEventArgs e)
    {
        if (!StageEntry())
        {
            UpdateRuleToggle();
            return;
        }

        var enable = CheckedRules < TotalRules;
        var defaultKeys = _defaults.Select(entry => entry.Key);
        if (enable)
            _disabledDefaults.ExceptWith(defaultKeys);
        else
            _disabledDefaults.UnionWith(defaultKeys);

        for (var i = 0; i < _entries.Count; i++)
            _entries[i] = _entries[i] with { Enabled = enable };
        Refresh(_editing);
    }

    private void OnExclude(object? s, RoutedEventArgs e) { _action = DictionaryAction.Exclude; UpdateButtons(); }
    private void OnReplace(object? s, RoutedEventArgs e) { _action = DictionaryAction.Replace; UpdateButtons(); }
    private void OnSpelling(object? s, RoutedEventArgs e) { _kind = IssueKind.Spelling; UpdateButtons(); }
    private void OnSpacing(object? s, RoutedEventArgs e) { _kind = IssueKind.Spacing; UpdateButtons(); }
    private void OnOther(object? s, RoutedEventArgs e) { _kind = IssueKind.Other; UpdateButtons(); }
    private DictionaryEntry Draft => new(_action, (Target.Text ?? "").Trim(),
        _action == DictionaryAction.Replace ? (Replacement.Text ?? "").Trim() : "",
        _action == DictionaryAction.Replace ? _kind : IssueKind.Spelling,
        _action == DictionaryAction.Replace ? (Reason.Text ?? "").Trim() : "",
        _editing < 0 || _showDefaults || _entries[_editing].Enabled,
        _action == DictionaryAction.Replace && _editing >= 0 && !_showDefaults && _entries[_editing].MatchInsideWord);

    private bool DraftChanged => !_showDefaults && (_editing >= 0
        ? Draft != _entries[_editing]
        : Draft.Target.Length > 0 || Draft.Replacement.Length > 0 || Draft.Reason.Length > 0);

    private bool StageEntry()
    {
        if (!DraftChanged) return true;
        var entry = Draft;
        if (entry.Target.Length == 0 || entry.Action == DictionaryAction.Replace &&
            (entry.Replacement.Length == 0 || entry.Target == entry.Replacement) ||
            entry.Target.Contains('\n') || entry.Target.Contains('\r') ||
            entry.Replacement.Contains('\n') || entry.Replacement.Contains('\r'))
        {
            Error.Text = T("대상과 대체 표현을 확인해 주세요.", "Check the expression and replacement.");
            return false;
        }
        if (_entries.Where((_, i) => i != _editing).Any(item => item.Key == entry.Key))
        {
            Error.Text = T("같은 유형의 대상 표현이 이미 있습니다.", "This expression is already registered for this action.");
            return false;
        }
        if (_editing >= 0) _entries[_editing] = entry;
        else
        {
            _editing = _entries.Count;
            _entries.Add(entry);
        }
        return true;
    }

    private void OnSaveEntry(object? s, RoutedEventArgs e)
    {
        if (StageEntry()) Refresh(_editing);
    }

    private bool HasChanges => DraftChanged || !_entries.SequenceEqual(_original.Custom) ||
        !_disabledDefaults.SetEquals(_original.DisabledDefaults);

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!_allowClose && HasChanges)
        {
            e.Cancel = true;
            MainContent.IsEnabled = false;
            DiscardPrompt.IsVisible = true;
            KeepEditingButton.Focus();
        }
        base.OnClosing(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || e.Key != Key.Escape) return;
        e.Handled = true;
        if (DiscardPrompt.IsVisible) OnKeepEditing(this, e);
        else Close(false);
    }

    private void OnKeepEditing(object? s, RoutedEventArgs e)
    {
        DiscardPrompt.IsVisible = false;
        MainContent.IsEnabled = true;
        CancelButton.Focus();
    }

    private void OnDiscard(object? s, RoutedEventArgs e)
    {
        _allowClose = true;
        Close(false);
    }

    private void OnCancel(object? s, RoutedEventArgs e) => Close(false);

    private void OnDone(object? s, RoutedEventArgs e)
    {
        if (!HasChanges)
        {
            Close(false);
            return;
        }
        if (!StageEntry()) return;
        try
        {
            CorrectionDictionary.Save(new(_entries, _disabledDefaults));
            _allowClose = true;
            Close(true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Error.Text = ex.Message;
        }
    }
}
