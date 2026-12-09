using System.Globalization;

namespace SubtitleEdit.Plugins.KoreanSpellCheck;

internal sealed class UiStrings
{
    internal const string PluginAuthor = "@12si27";
    internal const string KiwiLicense = "Apache 2.0";
    internal const string KiwiCreditFormat = ") · Kiwi {0} (";
    internal const string CsvFileType = "CSV";
    internal const string JsonFileType = "JSON";

    private static readonly UiStrings Korean = new()
    {
        Title = "한국어 맞춤법 검사기",
        LoadingModel = "모델 로드 및 자막 분석 중…",
        LanguageWarningTitle = "한국어 자막이 아닌 것 같습니다",
        LanguageWarningMessage = "검사할 자막에서 한글을 찾지 못했습니다. 계속할까요?",
        Continue = "계속",
        EditHint = "제안 텍스트를 더블 클릭하여 직접 수정할 수 있습니다.",
        EditSuggestedText = "제안 텍스트 수정",
        BuiltInDictionary = "기본 사전",
        CustomDictionary = "사용자 지정",
        Import = "가져오기",
        Export = "내보내기",
        NewEntry = "새 항목",
        ActionLabel = "작업 유형",
        Exclude = "제외",
        Replace = "대체",
        Expression = "대상 표현",
        Replacement = "대체 표현",
        CorrectionType = "교정 유형",
        OptionalReason = "제안 사유 (선택)",
        SaveEntry = "항목 저장",
        Save = "저장",
        DiscardDictionaryPrompt = "교정 사전의 변경 사항을 저장하지 않고 닫을까요?",
        DiscardChanges = "저장 안 함",
        Delete = "삭제",
        InvalidExpressions = "대상과 대체 표현을 확인해 주세요.",
        DuplicateExpression = "같은 유형의 대상 표현이 이미 있습니다.",
        ImportDictionaryTitle = "사용자 사전 가져오기",
        NoNewEntries = "추가할 항목이 없습니다.",
        InvalidDictionaryFile = "사용자 사전 JSON 형식을 확인해 주세요.",
        ExportDictionaryTitle = "사용자 사전 내보내기",
        DeleteEntryFormat = "{0} 삭제",
        RulesInUseFormat = "{0:N0}개 규칙 사용",
        ApplyDictionary = "교정 사전 적용",
        ManageDictionary = "사전 관리",
        MissingDefaultDictionary = "기본 교정 사전을 찾을 수 없습니다.",
        InvalidDefaultDictionary = "기본 교정 사전 형식이 올바르지 않습니다.",
        InvalidDictionary = "교정 사전 형식이 올바르지 않습니다.",
        AddDictionaryExclusionFormat = "‘{0}’ 제외 사전에 추가",
        ExcludeAmbiguous = "모호한 교정 제외",
        ExportCsv = "CSV 저장",
        ExportCsvTitle = "맞춤법 검사 결과 CSV 내보내기",
        CsvExportFailedFormat = "CSV 내보내기 실패 · {0}",
        CreditPluginBy = "Plugin by 12시27분 (",
        SelectAll = "모든 수정 제안 선택",
        Suggestions = "수정 제안",
        FilterAll = "전체",
        ColumnKind = "종류",
        ColumnOriginal = "원문",
        ColumnSuggestion = "제안",
        NoSubtitlesStatus = "검사할 자막이 없습니다.",
        NoSubtitlesTitle = "검사할 자막이 없습니다",
        NoSubtitlesDescription = "자막을 선택한 뒤 다시 실행해 주세요.",
        NoSuggestionsTitle = "수정 제안이 없습니다",
        NoSuggestionsDescription = "검사 결과가 있으면 이곳에서 원문과 제안을 비교할 수 있습니다.",
        NoSuggestionsSummaryFormat = "검사한 자막 {0}개에서 수정 제안을 찾지 못했습니다.",
        ResultsSummaryFormat = "{0}줄 중 {1}줄 제안",
        ApplyCountFormat = "적용할 자막 {0}개",
        Cancel = "취소",
        DiscardChangesPrompt = "변경한 내용을 적용하지 않고 닫을까요?",
        Close = "닫기",
        ApplySelected = "선택 적용",
        ApplyRowAutomationFormat = "{0}번 자막 수정 적용",
        EditRowAutomationFormat = "{0}번 자막 제안 편집",
        CommitRowAutomationFormat = "{0}번 자막 제안 편집 적용",
        SpellingKind = "맞춤법·오타",
        SpacingKind = "띄어쓰기",
        BothKinds = "맞춤법·오타, 띄어쓰기",
        ErrorTitle = "검사 중 문제가 발생했습니다",
        RequiresSubtitleParagraphs = "자막 항목 정보를 제공하는 Subtitle Edit 5 버전이 필요합니다.",
        MissingLibraryFormat = "Kiwi {0} 라이브러리를 찾을 수 없습니다. 플러그인 ZIP을 다시 설치하거나 {1}에 파일 경로를 지정하세요.",
        UnsupportedPlatform = "Kiwi 연동은 Linux·macOS·Windows의 x64와 ARM64를 지원합니다.",
        LibraryVersionMismatchFormat = "Kiwi {0}이 필요합니다. 현재 라이브러리 버전은 {1}입니다.",
        MissingModelFormat = "Kiwi {0} base 모델의 {1} 파일이 없습니다. 플러그인 ZIP을 다시 설치하거나 {2}에 모델 폴더를 지정하세요.",
        ModelHashMismatchFormat = "Kiwi {0} base 모델과 일치하지 않는 파일입니다. ({1})",
        NativeErrorFormat = "Kiwi 검사 오류 · {0}",
        UnknownNativeError = "오류 정보 없음",
        InvalidSuggestionRange = "맞춤법 제안의 원문 범위를 벗어났습니다.",
        AppliedFormat = "한국어 맞춤법 검사 결과를 {0}개 자막에 적용했습니다.",
    };

    private static readonly UiStrings English = new()
    {
        Title = "Korean Spell Check",
        LoadingModel = "Loading model and analyzing subtitles…",
        LanguageWarningTitle = "This may not be Korean subtitles",
        LanguageWarningMessage = "No Hangul was found in the subtitles to check. Continue?",
        Continue = "Continue",
        EditHint = "Double-click suggestion text to edit it.",
        EditSuggestedText = "Edit suggested text",
        BuiltInDictionary = "Built-in",
        CustomDictionary = "Custom",
        Import = "Import",
        Export = "Export",
        NewEntry = "New",
        ActionLabel = "Action",
        Exclude = "Exclude",
        Replace = "Replace",
        Expression = "Expression",
        Replacement = "Replacement",
        CorrectionType = "Correction type",
        OptionalReason = "Suggestion reason (optional)",
        SaveEntry = "Save entry",
        Save = "Save",
        DiscardDictionaryPrompt = "Close without saving dictionary changes?",
        DiscardChanges = "Discard changes",
        Delete = "Delete",
        InvalidExpressions = "Check the expression and replacement.",
        DuplicateExpression = "This expression is already registered for this action.",
        ImportDictionaryTitle = "Import custom dictionary",
        NoNewEntries = "No new entries.",
        InvalidDictionaryFile = "Check the custom dictionary JSON format.",
        ExportDictionaryTitle = "Export custom dictionary",
        DeleteEntryFormat = "Delete {0}",
        RulesInUseFormat = "{0:N0} rules in use",
        ApplyDictionary = "Apply correction dictionary",
        ManageDictionary = "Manage dictionary",
        MissingDefaultDictionary = "The default correction dictionary is missing.",
        InvalidDefaultDictionary = "Invalid default correction dictionary.",
        InvalidDictionary = "Invalid correction dictionary.",
        AddDictionaryExclusionFormat = "Add ‘{0}’ to dictionary exclusions",
        ExcludeAmbiguous = "Exclude ambiguous suggestions",
        ExportCsv = "Export CSV",
        ExportCsvTitle = "Export spelling-check results to CSV",
        CsvExportFailedFormat = "CSV export failed · {0}",
        CreditPluginBy = "Plugin by 12si27 (",
        SelectAll = "Select all suggestions",
        Suggestions = "Suggestions",
        FilterAll = "All",
        ColumnKind = "Type",
        ColumnOriginal = "Original",
        ColumnSuggestion = "Suggestion",
        NoSubtitlesStatus = "There are no subtitles to check.",
        NoSubtitlesTitle = "No subtitles to check",
        NoSubtitlesDescription = "Select subtitles and run the check again.",
        NoSuggestionsTitle = "No suggestions found",
        NoSuggestionsDescription = "Suggestions will appear here with the original text for comparison.",
        NoSuggestionsSummaryFormat = "Checked {0} subtitles; no suggestions found.",
        ResultsSummaryFormat = "Suggestions on {1} of {0} lines",
        ApplyCountFormat = "Subtitles to apply: {0}",
        Cancel = "Cancel",
        DiscardChangesPrompt = "Close without applying your changes?",
        Close = "Close",
        ApplySelected = "Apply selected",
        ApplyRowAutomationFormat = "Apply changes to subtitle {0}",
        EditRowAutomationFormat = "Edit suggestion for subtitle {0}",
        CommitRowAutomationFormat = "Apply edited suggestion for subtitle {0}",
        SpellingKind = "Spelling · typos",
        SpacingKind = "Spacing",
        BothKinds = "Spelling · typos, spacing",
        ErrorTitle = "The check failed",
        RequiresSubtitleParagraphs = "This feature requires a Subtitle Edit 5 version that provides subtitle entries.",
        MissingLibraryFormat = "Kiwi {0} library is missing. Reinstall the plugin ZIP or set {1} to the library file path.",
        UnsupportedPlatform = "Kiwi is supported on Linux, macOS, and Windows (x64 and ARM64).",
        LibraryVersionMismatchFormat = "Kiwi {0} is required; the loaded library is version {1}.",
        MissingModelFormat = "Kiwi {0} base model file {1} is missing. Reinstall the plugin ZIP or set {2} to the model folder.",
        ModelHashMismatchFormat = "File does not match the Kiwi {0} base model: {1}.",
        NativeErrorFormat = "Kiwi error · {0}",
        UnknownNativeError = "No error details.",
        InvalidSuggestionRange = "A suggestion points outside its original subtitle text.",
        AppliedFormat = "Applied spelling-check results to {0} subtitles.",
    };

    public required string Title { get; init; }
    public required string LoadingModel { get; init; }
    public required string LanguageWarningTitle { get; init; }
    public required string LanguageWarningMessage { get; init; }
    public required string Continue { get; init; }
    public required string EditHint { get; init; }
    public required string EditSuggestedText { get; init; }
    public required string BuiltInDictionary { get; init; }
    public required string CustomDictionary { get; init; }
    public required string Import { get; init; }
    public required string Export { get; init; }
    public required string NewEntry { get; init; }
    public required string ActionLabel { get; init; }
    public required string Exclude { get; init; }
    public required string Replace { get; init; }
    public required string Expression { get; init; }
    public required string Replacement { get; init; }
    public required string CorrectionType { get; init; }
    public required string OptionalReason { get; init; }
    public required string SaveEntry { get; init; }
    public required string Save { get; init; }
    public required string DiscardDictionaryPrompt { get; init; }
    public required string DiscardChanges { get; init; }
    public required string Delete { get; init; }
    public required string InvalidExpressions { get; init; }
    public required string DuplicateExpression { get; init; }
    public required string ImportDictionaryTitle { get; init; }
    public required string NoNewEntries { get; init; }
    public required string InvalidDictionaryFile { get; init; }
    public required string ExportDictionaryTitle { get; init; }
    public required string DeleteEntryFormat { get; init; }
    public required string RulesInUseFormat { get; init; }
    public required string ApplyDictionary { get; init; }
    public required string ManageDictionary { get; init; }
    public required string MissingDefaultDictionary { get; init; }
    public required string InvalidDefaultDictionary { get; init; }
    public required string InvalidDictionary { get; init; }
    public required string AddDictionaryExclusionFormat { get; init; }
    public required string ExcludeAmbiguous { get; init; }
    public required string ExportCsv { get; init; }
    public required string ExportCsvTitle { get; init; }
    public required string CsvExportFailedFormat { get; init; }
    public required string CreditPluginBy { get; init; }
    public required string SelectAll { get; init; }
    public required string Suggestions { get; init; }
    public required string FilterAll { get; init; }
    public required string ColumnKind { get; init; }
    public required string ColumnOriginal { get; init; }
    public required string ColumnSuggestion { get; init; }
    public required string NoSubtitlesStatus { get; init; }
    public required string NoSubtitlesTitle { get; init; }
    public required string NoSubtitlesDescription { get; init; }
    public required string NoSuggestionsTitle { get; init; }
    public required string NoSuggestionsDescription { get; init; }
    public required string NoSuggestionsSummaryFormat { get; init; }
    public required string ResultsSummaryFormat { get; init; }
    public required string ApplyCountFormat { get; init; }
    public required string Cancel { get; init; }
    public required string DiscardChangesPrompt { get; init; }
    public required string Close { get; init; }
    public required string ApplySelected { get; init; }
    public required string ApplyRowAutomationFormat { get; init; }
    public required string EditRowAutomationFormat { get; init; }
    public required string CommitRowAutomationFormat { get; init; }
    public required string SpellingKind { get; init; }
    public required string SpacingKind { get; init; }
    public required string BothKinds { get; init; }
    public required string ErrorTitle { get; init; }
    public required string RequiresSubtitleParagraphs { get; init; }
    public required string MissingLibraryFormat { get; init; }
    public required string UnsupportedPlatform { get; init; }
    public required string LibraryVersionMismatchFormat { get; init; }
    public required string MissingModelFormat { get; init; }
    public required string ModelHashMismatchFormat { get; init; }
    public required string NativeErrorFormat { get; init; }
    public required string UnknownNativeError { get; init; }
    public required string InvalidSuggestionRange { get; init; }
    public required string AppliedFormat { get; init; }

    internal static UiStrings For(string? uiLanguage)
    {
        var language = (uiLanguage ?? string.Empty).Trim().Replace('_', '-');
        return language.StartsWith("Korean", StringComparison.OrdinalIgnoreCase) ||
               language.Equals("ko", StringComparison.OrdinalIgnoreCase) ||
               language.StartsWith("ko-", StringComparison.OrdinalIgnoreCase) ||
               language.StartsWith("한국어", StringComparison.OrdinalIgnoreCase)
            ? Korean
            : English;
    }

    internal string Format(string format, params object[] arguments) =>
        string.Format(CultureInfo.CurrentCulture, format, arguments);

    internal string Reason(SuggestionReason reason) => (ReferenceEquals(this, Korean), reason) switch
    {
        (true, SuggestionReason.Typo) => "오타로 의심되는 표현입니다.",
        (true, SuggestionReason.Particle) => "체언과 뒤따르는 조사를 붙여 쓸 것을 제안합니다.",
        (true, SuggestionReason.SingleMorpheme) => "하나의 형태소로 분석되어 붙여 쓸 것을 제안합니다.",
        (true, SuggestionReason.DeterminerNoun) => "관형사와 뒤따르는 명사를 띄어 쓸 것을 제안합니다.",
        (true, SuggestionReason.NounDeterminer) => "명사와 뒤따르는 관형사를 띄어 쓸 것을 제안합니다.",
        (true, SuggestionReason.EndingNoun) => "관형형 어미와 뒤따르는 명사를 띄어 쓸 것을 제안합니다.",
        (true, SuggestionReason.Adverb) => "부사와 뒤따르는 말을 띄어 쓸 것을 제안합니다.",
        (true, SuggestionReason.Auxiliary) => "연결 어미와 뒤따르는 보조 용언을 띄어 쓸 것을 제안합니다.",
        (true, SuggestionReason.DependentNoun) => "의존 명사와 뒤따르는 용언을 띄어 쓸 것을 제안합니다.",
        (true, _) => "분석된 형태소 사이를 띄어 쓸 것을 제안합니다.",
        (false, SuggestionReason.Typo) => "This expression may contain a typo.",
        (false, SuggestionReason.Particle) => "Joining the nominal and the following particle is suggested.",
        (false, SuggestionReason.SingleMorpheme) => "Joining the text is suggested because it was analyzed as a single morpheme.",
        (false, SuggestionReason.DeterminerNoun) => "A space is suggested between the determiner and the following noun.",
        (false, SuggestionReason.NounDeterminer) => "A space is suggested between the noun and the following determiner.",
        (false, SuggestionReason.EndingNoun) => "A space is suggested between the adnominal ending and the following noun.",
        (false, SuggestionReason.Adverb) => "A space is suggested between the adverb and the following word.",
        (false, SuggestionReason.Auxiliary) => "A space is suggested between the connective ending and the following auxiliary verb.",
        (false, SuggestionReason.DependentNoun) => "A space is suggested between the dependent noun and the following verb.",
        _ => "A space is suggested between the analyzed morphemes.",
    };

    internal string RulesInUse(int count) => !IsKorean && count == 1 ? "1 rule in use" : Format(RulesInUseFormat, count);

    private bool IsKorean => ReferenceEquals(this, Korean);
    internal string DictionaryReason => IsKorean ? "교정 사전에 등록된 표현입니다." : "This expression is in the correction dictionary.";
    internal string DictionaryKind => IsKorean ? "교정 사전" : "Correction dictionary";
    internal string OtherKind => IsKorean ? "기타" : "Other";

    internal string ReasonHeading => ReferenceEquals(this, Korean) ? "제안 사유" : "Suggestion details";
    internal string OriginalSuggestionsNote => ReferenceEquals(this, Korean)
        ? "직접 수정하기 전 제안 기준" : "Based on the original suggestions";
}
