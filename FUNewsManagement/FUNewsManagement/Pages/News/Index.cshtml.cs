using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer.Models;
using BusinessLayer.Interfaces;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Data;

namespace PresentationLayer.Pages.News
{
    public class IndexModel : PageModel
    {
        private readonly INewsService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly INotificationService _notifier;
        private readonly FUNewsManagementContext _context;
        private readonly IReportService _dashboardService;

        public IndexModel(INewsService newsService, ICategoryService categoryService, ITagService tagService, INotificationService notifier, FUNewsManagementContext context, IReportService dashboardService)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _tagService = tagService;
            _notifier = notifier;
            _context = context;
            _dashboardService = dashboardService;
        }

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }
        [BindProperty(SupportsGet = true)]
        public short? CategoryId { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? From { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? To { get; set; }

        public List<NewsArticle> NewsArticles { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();

        // Create
        [BindProperty]
        public NewsArticle NewNews { get; set; } = new();
        [BindProperty]
        public List<short> SelectedTagsCreate { get; set; } = new();

        // Edit
        [BindProperty]
        public NewsArticle EditNews { get; set; } = new();
        [BindProperty]
        public List<int> SelectedTagsEdit { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = (List<Category>)await _categoryService.GetAllAsync();
            Tags = (List<Tag>)await _tagService.GetAllAsync();
            NewsArticles = (List<NewsArticle>)await _newsService.SearchAsync(Q, CategoryId, From, To);
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return Unauthorized();

            if (ModelState.IsValid) return RedirectToPage();
            else
            {
                var allNews = await _newsService.GetAllAsync();
                int maxId = allNews?
                .Select(a => int.Parse(a.NewsArticleId))
                .DefaultIfEmpty(0)
                .Max() ?? 0;

                string nextId = (maxId + 1).ToString();
                NewNews.NewsArticleId = nextId;
                NewNews.Tags = new List<Tag>();
                foreach (var tId in SelectedTagsCreate ?? new List<short>())
                {
                    var tag = await _tagService.GetByIdAsync(tId);
                    if (tag != null) NewNews.Tags.Add(tag);
                }

                await _newsService.AddAsync(NewNews);
                await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
                await _notifier.News(NewNews);
                await Task.Delay(200);
                return RedirectToPage();
            }
            
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return Unauthorized();

            if (ModelState.IsValid)
            {
                Categories = (List<Category>)await _categoryService.GetAllAsync();
                Tags = (List<Tag>)await _tagService.GetAllAsync();
                return Page();
            }

            var news = await _newsService.GetByIdAsync(EditNews.NewsArticleId);
            if (news == null) return NotFound();

            // ✅ Load kèm Tags (nếu GetByIdAsync chưa Include)
            _context.Entry(news).Collection(n => n.Tags).Load();

            news.NewsTitle = EditNews.NewsTitle;
            news.Headline = EditNews.Headline;
            news.NewsContent = EditNews.NewsContent;
            news.CategoryId = EditNews.CategoryId;
            news.NewsStatus = EditNews.NewsStatus;
            news.UpdatedById = (short)userId;
            news.ModifiedDate = DateTime.Now;

            // ✅ Xóa tag cũ
            news.Tags.Clear();

            // ✅ Gắn lại tag (lấy từ DB, không tạo mới)
            if (SelectedTagsEdit != null)
            {
                var selectedTags = await _context.Tags
                    .Where(t => SelectedTagsEdit.Contains(t.TagId))
                    .ToListAsync();

                foreach (var tag in selectedTags)
                {
                    news.Tags.Add(tag);
                }
            }

            await _newsService.UpdateAsync(news);
            await _notifier.News(news);
            await Task.Delay(200);
            return RedirectToPage();

        }



        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            await _newsService.DeleteAsync(id);
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.NewsDeleted(id);
            await Task.Delay(200);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDuplicateAsync(string id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return Unauthorized();

            var duplicatedNews = await _newsService.DuplicateAsync(id, (short)userId);

            // Gửi SignalR để các tab khác nhận bài viết mới
            if (duplicatedNews != null)
            {
                await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
                await _notifier.News(duplicatedNews);
                await Task.Delay(200);
            }
            return RedirectToPage();
        }
    }
}
