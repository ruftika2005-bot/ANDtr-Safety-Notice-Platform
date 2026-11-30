using ANDtr_Safety_Notice_Platform.Models.SmartSearch;
using ANDtr_Safety_Notice_Platform.Services.SmartSearch;
using Microsoft.AspNetCore.Mvc;

namespace ANDtr_Safety_Notice_Platform.Controllers;

public class SmartSearchController : Controller
{
    private readonly SmartSearchJsonStore _store;
    private readonly SmartSearchService _search;

    public SmartSearchController(IWebHostEnvironment environment)
    {
        _store = new SmartSearchJsonStore(environment);
        _search = new SmartSearchService();
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? keyword, bool includeSimilar = true)
    {
        var data = await _store.ReadAsync();
        var model = new SmartSearchPageViewModel
        {
            Keyword = keyword,
            IncludeSimilarTerms = includeSimilar
        };

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            model.Results = _search.Search(keyword, includeSimilar, data);
            model.Suggestions = _search.GetSuggestions(keyword, data);
            model.DidYouMean = _search.GetDidYouMean(keyword, data);
        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Suggestions(string? term)
    {
        var data = await _store.ReadAsync();
        return Json(_search.GetSuggestions(term, data));
    }
}
