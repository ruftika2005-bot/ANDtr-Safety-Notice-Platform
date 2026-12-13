using System.Text.Json;
using ANDtr_Safety_Notice_Platform.Models.SmartSearch;

namespace ANDtr_Safety_Notice_Platform.Services.SmartSearch;

public sealed class SmartSearchJsonStore
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public SmartSearchJsonStore(IWebHostEnvironment env)
    {
        var folder = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(folder);
        _path = Path.Combine(folder, "smart-search-data.json");
        if (!File.Exists(_path))
            File.WriteAllText(_path, JsonSerializer.Serialize(Seed(), Options));
    }

    public async Task<SmartSearchData> ReadAsync()
    {
        await Gate.WaitAsync();
        try
        {
            var json = await File.ReadAllTextAsync(_path);
            return JsonSerializer.Deserialize<SmartSearchData>(json, Options) ?? Seed();
        }
        finally { Gate.Release(); }
    }

    private static SmartSearchData Seed() => new()
    {
        Notices = new()
        {
            new() { NoticeId=1, Title="Pacemaker Lead Recall", Manufacturer="CardioSafe", EquipmentType="Pacemaker", Summary="Potential lead fracture may interrupt pacing", Description="A batch of pacemaker leads may fracture during normal use.", Severity="High", DatePublished=new DateTime(2026,2,12) },
            new() { NoticeId=2, Title="Cardiac Pacemaker Safety Notice", Manufacturer="MediCore Devices", EquipmentType="Pacemaker", Summary="Software setting may reset after restart", Description="Some devices may revert to a default pacing setting after restart.", Severity="Medium", DatePublished=new DateTime(2026,3,4) },
            new() { NoticeId=3, Title="Implantable Device Battery Alert", Manufacturer="VitalTech", EquipmentType="Implantable cardiac device", Summary="Battery depletion may occur earlier than expected", Description="A limited production batch may show accelerated battery depletion.", Severity="Critical", DatePublished=new DateTime(2026,4,18) },
            new() { NoticeId=4, Title="Infusion Pump Flow Rate Notice", Manufacturer="MediCorp", EquipmentType="Infusion Pump", Summary="Incorrect flow rate may occur under a specific configuration", Description="The pump may deliver fluid outside the programmed rate.", Severity="High", DatePublished=new DateTime(2026,5,9) },
            new() { NoticeId=5, Title="Ventilator Software Update", Manufacturer="BreathTech", EquipmentType="Ventilator", Summary="Firmware update addresses an alarm issue", Description="An alarm may be delayed in a limited operating mode.", Severity="Medium", DatePublished=new DateTime(2026,6,2) }
        },
        Synonyms = new()
        {
            new() { SynonymId=1, Term="pacemaker", SimilarTerms=new(){"cardiac pacemaker","heart pacer","pacing device"} },
            new() { SynonymId=2, Term="battery", SimilarTerms=new(){"power cell","battery depletion","battery life"} },
            new() { SynonymId=3, Term="infusion pump", SimilarTerms=new(){"drug pump","fluid pump"} },
            new() { SynonymId=4, Term="ventilator", SimilarTerms=new(){"breathing machine","respirator"} },
            new() { SynonymId=5, Term="recall", SimilarTerms=new(){"safety alert","withdrawal","product correction"} }
        }
    };
}
