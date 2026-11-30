namespace ANDtr_Safety_Notice_Platform.Models.SmartSearch;

public sealed class SmartSearchData
{
    public List<SmartSearchNotice> Notices { get; set; } = new();
    public List<SmartSearchSynonym> Synonyms { get; set; } = new();
}

public sealed class SmartSearchNotice
{
    public int NoticeId { get; set; }
    public string Title { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string EquipmentType { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Description { get; set; } = "";
    public string Severity { get; set; } = "Medium";
    public DateTime DatePublished { get; set; }
}

public sealed class SmartSearchSynonym
{
    public int SynonymId { get; set; }
    public string Term { get; set; } = "";
    public List<string> SimilarTerms { get; set; } = new();
}

public sealed class SmartSearchResult
{
    public SmartSearchNotice Notice { get; set; } = new();
    public string MatchReason { get; set; } = "";
}

public sealed class SmartSearchPageViewModel
{
    public string? Keyword { get; set; }
    public bool IncludeSimilarTerms { get; set; } = true;
    public string? DidYouMean { get; set; }
    public List<string> Suggestions { get; set; } = new();
    public List<SmartSearchResult> Results { get; set; } = new();
}
