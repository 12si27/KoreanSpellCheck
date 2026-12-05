using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace SubtitleEdit.Plugins.KoreanSpellCheck;

public partial class DictionaryWindow : Window
{
    private readonly UiStrings _strings;
    private readonly List<DictionaryEntry> _entries;
    private DictionaryAction _action = DictionaryAction.Replace;
    private IssueKind _kind = IssueKind.Spelling;
    private int _editing = -1;
    private bool Ko => _strings.IsKorean;
    private string T(string ko, string en) => Ko ? ko : en;
    public DictionaryWindow() : this(UiStrings.For("ko"), [], null) { }
    internal DictionaryWindow(UiStrings strings, IReadOnlyList<DictionaryEntry> entries, PreviewWindow? owner)
    {
        _strings = strings;
        _entries = entries.ToList();
        InitializeComponent();
        if (owner is not null)
        {
            Background = owner.Background;
            foreach (var key in new[] { "ReviewSurface", "ReviewBorder", "ReviewFieldBorder", "ReviewButton", "ReviewHover", "ReviewAccent", "ReviewAccentSoft", "ReviewOnAccent", "ReviewSelected", "ReviewMuted" })
                Resources[key] = owner.Resources[key];
        }
        Title = Heading.Text = T("교정 사전", "Correction dictionary");
        Description.Text = T("교정에서 제외하거나 직접 대체할 표현을 관리합니다.", "Manage excluded and replacement expressions.");
        NewButton.Content = T("새 항목", "New"); DeleteButton.Content = T("삭제", "Delete");
        ActionLabel.Text = T("작업 유형", "Action"); ExcludeButton.Content = T("제외", "Exclude"); ReplaceButton.Content = T("대체", "Replace");
        TargetLabel.Text = T("대상 표현", "Expression"); ReplacementLabel.Text = T("대체 표현", "Replacement");
        KindLabel.Text = T("교정 유형", "Correction type"); SpellingButton.Content = strings.SpellingKind; SpacingButton.Content = strings.SpacingKind; OtherButton.Content = strings.OtherKind;
        ReasonLabel.Text = T("제안 사유 (선택)", "Suggestion reason (optional)"); SaveEntryButton.Content = T("항목 저장", "Save entry");
        Hint.Text = T("변경 사항은 저장을 눌러야 적용됩니다.", "Changes are applied when saved."); CancelButton.Content = strings.Cancel; DoneButton.Content = T("저장", "Save");
        Entries.ItemTemplate = new FuncDataTemplate<DictionaryEntry>((entry, _) => entry is null ? null : BuildEntry(entry));
        Refresh(); NewEntry();
    }
    internal IReadOnlyList<DictionaryEntry> Result => _entries;
    private Control BuildEntry(DictionaryEntry e)
    {
        var panel = new StackPanel { Margin = new Thickness(12, 9), Spacing = 3 };
        panel.Children.Add(new TextBlock { Text = e.Action == DictionaryAction.Exclude ? e.Target : $"{e.Target} → {e.Replacement}", TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = FontWeight.SemiBold });
        panel.Children.Add(new TextBlock { Text = e.Action == DictionaryAction.Exclude ? T("제외", "Exclude") : $"{T("대체", "Replace")} · {KindName(e.Kind)}", FontSize = 12, Foreground = (IBrush)Resources["ReviewMuted"]! });
        return new Border { BorderBrush = (IBrush)Resources["ReviewBorder"]!, BorderThickness = new Thickness(0, 0, 0, 1), Child = panel };
    }
    private string KindName(IssueKind kind) => kind switch { IssueKind.Spelling => _strings.SpellingKind, IssueKind.Spacing => _strings.SpacingKind, _ => _strings.OtherKind };
    private void Refresh() { Entries.ItemsSource = null; Entries.ItemsSource = _entries.ToArray(); }
    private void NewEntry() { _editing = -1; Entries.SelectedIndex = -1; Target.Text = Replacement.Text = Reason.Text = ""; _action = DictionaryAction.Replace; _kind = IssueKind.Spelling; Error.Text = ""; UpdateButtons(); }
    private void UpdateButtons()
    {
        ExcludeButton.Classes.Set("active", _action == DictionaryAction.Exclude); ReplaceButton.Classes.Set("active", _action == DictionaryAction.Replace);
        SpellingButton.Classes.Set("active", _kind == IssueKind.Spelling); SpacingButton.Classes.Set("active", _kind == IssueKind.Spacing); OtherButton.Classes.Set("active", _kind == IssueKind.Other);
        ReplacementFields.IsVisible = _action == DictionaryAction.Replace;
    }
    private void OnSelect(object? sender, SelectionChangedEventArgs e)
    {
        if (Entries.SelectedIndex < 0) return;
        _editing = Entries.SelectedIndex; var entry = _entries[_editing];
        Target.Text = entry.Target; Replacement.Text = entry.Replacement; Reason.Text = entry.Reason; _action = entry.Action; _kind = entry.Kind; Error.Text = ""; UpdateButtons();
    }
    private void OnNew(object? s, RoutedEventArgs e) => NewEntry();
    private void OnDelete(object? s, RoutedEventArgs e) { if (_editing >= 0) { _entries.RemoveAt(_editing); Refresh(); NewEntry(); } }
    private void OnExclude(object? s, RoutedEventArgs e) { _action = DictionaryAction.Exclude; UpdateButtons(); }
    private void OnReplace(object? s, RoutedEventArgs e) { _action = DictionaryAction.Replace; UpdateButtons(); }
    private void OnSpelling(object? s, RoutedEventArgs e) { _kind = IssueKind.Spelling; UpdateButtons(); }
    private void OnSpacing(object? s, RoutedEventArgs e) { _kind = IssueKind.Spacing; UpdateButtons(); }
    private void OnOther(object? s, RoutedEventArgs e) { _kind = IssueKind.Other; UpdateButtons(); }
    private void OnSaveEntry(object? s, RoutedEventArgs e)
    {
        var target = (Target.Text ?? "").Trim(); var replacement = (Replacement.Text ?? "").Trim();
        if (target.Length == 0 || (_action == DictionaryAction.Replace && (replacement.Length == 0 || target == replacement)) || target.Contains('\n') || target.Contains('\r') || replacement.Contains('\n') || replacement.Contains('\r'))
        { Error.Text = T("대상과 대체 표현을 확인해 주세요.", "Check the expression and replacement."); return; }
        if (_entries.Where((_, i) => i != _editing).Any(x => x.Action == _action && x.Target == target))
        { Error.Text = T("같은 유형의 대상 표현이 이미 있습니다.", "This expression is already registered for this action."); return; }
        var entry = new DictionaryEntry(_action, target, _action == DictionaryAction.Replace ? replacement : "", _kind, _action == DictionaryAction.Replace ? (Reason.Text ?? "").Trim() : "");
        if (_editing >= 0) _entries[_editing] = entry; else { _editing = _entries.Count; _entries.Add(entry); }
        var selected = _editing; Refresh(); Entries.SelectedIndex = selected; Error.Text = "";
    }
    private void OnCancel(object? s, RoutedEventArgs e) => Close(false);
    private void OnDone(object? s, RoutedEventArgs e)
    {
        if (_editing >= 0 || !string.IsNullOrWhiteSpace(Target.Text))
        {
            OnSaveEntry(s, e);
            if (!string.IsNullOrEmpty(Error.Text)) return;
        }
        try { CorrectionDictionary.Save(_entries); Close(true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { Error.Text = ex.Message; }
    }
}
