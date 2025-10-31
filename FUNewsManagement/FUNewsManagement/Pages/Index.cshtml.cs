using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagement.Pages
{
    public class IndexModel : PageModel
    {
        private readonly INewsService _newsService;

        public IndexModel(INewsService newsService)
        {
            _newsService = newsService;
        }

        public List<NewsArticle> NewsList { get; set; } = new();

        public async Task OnGetAsync()
        {
            var result = await _newsService.GetAllAsync();
            NewsList = result.ToList();
        }
    }
}
