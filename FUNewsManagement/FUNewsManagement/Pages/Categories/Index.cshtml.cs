using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;

namespace PresentationLayer.Pages.Categories
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;
        private readonly INewsService _newsService;
        private readonly IHubContext<NotificationHub> _hub;
        private readonly INotificationService _notifier;
        private readonly IReportService _dashboardService;
        public IndexModel(ICategoryService categoryService, INewsService newsService, IHubContext<NotificationHub> hub, INotificationService notification, IReportService dashboardService)
        {
            _categoryService = categoryService;
            _newsService = newsService;
            _hub = hub;
            _notifier = notification;
            _dashboardService = dashboardService;
        }

        [BindProperty]
        public Category Category { get; set; } = new();

        public IEnumerable<Category> Categories { get; set; } = new List<Category>();

        public Dictionary<short, List<NewsArticle>> ArticlesByCategory { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }

        public async Task OnGetAsync()
        {
            Categories = await _categoryService.SearchAsync(Q);

            var articles = (await _newsService.GetAllAsync()).ToList();
            ArticlesByCategory = articles
                .Where(a => a.CategoryId.HasValue)
                .GroupBy(a => a.CategoryId.Value)
                .ToDictionary(g => g.Key, g => g.Take(3).ToList());
        }

        // === CREATE ===
        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                TempData["ToastType"] = "error";
                TempData["ToastMessage"] = "Dữ liệu không hợp lệ!";
                return RedirectToPage();
            }

            await _categoryService.AddAsync(Category);
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.Category(Category);
            TempData["ToastType"] = "success";
            TempData["ToastMessage"] = "Thêm danh mục thành công!";
            return RedirectToPage();
        }

        // === EDIT ===
        public async Task<IActionResult> OnPostEditAsync()
        {
            if (!ModelState.IsValid)
            {
                TempData["ToastType"] = "error";
                TempData["ToastMessage"] = "Dữ liệu không hợp lệ!";
                return RedirectToPage();
            }

            await _categoryService.UpdateAsync(Category);
            await _notifier.Category(Category);
            TempData["ToastType"] = "success";
            TempData["ToastMessage"] = "Cập nhật danh mục thành công!";
            return RedirectToPage();
        }

        // === DELETE ===
        public async Task<IActionResult> OnPostDeleteAsync(short id)
        {
            try
            {
                await _categoryService.DeleteAsync(id);
                await _notifier.CategoryDeleted(id);
                await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
                TempData["ToastType"] = "success";
                TempData["ToastMessage"] = "Đã xóa danh mục!";
                return RedirectToPage();
            }
            catch (Exception ex)
            {
                TempData["ToastType"] = "error";
                TempData["ToastMessage"] = "Không thể xóa danh mục: " + ex.Message;
                return RedirectToPage();
            }
        }
    }
}
