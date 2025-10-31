using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer.Models;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;

namespace PresentationLayer.Pages.Tags
{
    public class IndexModel : PageModel
    {
        private readonly ITagService _tagService;
        private readonly INewsService _newsService;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IReportService _dashboardService;
        private readonly INotificationService _notifier;

        public IndexModel(ITagService tagService, INewsService newsService, IHubContext<NotificationHub> hubContext, IReportService dashboardService, INotificationService notifier)
        {
            _tagService = tagService;
            _newsService = newsService;
            _hubContext = hubContext;
            _dashboardService = dashboardService;
            _notifier = notifier;
        }

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }

        public List<Tag> Tags { get; set; } = new();

        public HashSet<int> UsedTagIds { get; set; } = new();

        public async Task OnGetAsync()
        {
            var all = (await _tagService.GetAllAsync()).ToList();
            if (!string.IsNullOrWhiteSpace(Q))
                all = all.Where(t => t.TagName.Contains(Q, StringComparison.OrdinalIgnoreCase)).ToList();

            Tags = all;

            UsedTagIds = (await _newsService.GetAllAsync())
                .Where(n => n.Tags != null)
                .SelectMany(n => n.Tags.Select(t => t.TagId))
                .ToHashSet();
        }

        public async Task<IActionResult> OnPostCreateAsync(Tag tag)
        {
            if (!ModelState.IsValid) return Page();

            await _tagService.AddAsync(tag);
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync(Tag tag)
        {
            if (!ModelState.IsValid) return Page();

            await _tagService.UpdateAsync(tag); // notifier tự lo
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(short id)
        {
            await _tagService.DeleteAsync(id); // notifier tự lo
            return RedirectToPage();
        }

    }
}
