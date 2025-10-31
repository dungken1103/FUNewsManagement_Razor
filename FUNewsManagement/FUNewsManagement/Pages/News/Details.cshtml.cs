using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DataAccessLayer.Models;
using BusinessLayer.Interfaces;

namespace PresentationLayer.Pages.News
{
    public class DetailsModel : PageModel
    {
        private readonly INewsService _newsService;
        private readonly ICommentService _commentService;
        private readonly INotificationService _notifier;
        private readonly IReportService _dashboardService;
        public DetailsModel(INewsService newsService, ICommentService commentService, INotificationService notification, IReportService dashboardService)
        {
            _newsService = newsService;
            _commentService = commentService;
            _notifier = notification;
            _dashboardService = dashboardService;
        }

        [BindProperty(SupportsGet = true)]
        public string Id { get; set; }

        public NewsArticle News { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
        [BindProperty]
        public string NewComment { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            News = await _newsService.GetByIdAsync(Id);
            if (News == null) return NotFound();
            Comments = await _commentService.GetCommentsByNewsIdAsync(Id);
            return Page();
        }

        public async Task<IActionResult> OnPostAddCommentAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();

            var comment = new Comment
            {
                NewsArticleId = Id,
                AuthorId = (short)userId,
                Content = NewComment,
                CreatedDate = DateTime.Now
            };

            await _commentService.AddCommentAsync(comment);
            await _notifier.Comment(comment);

            // Load lại để hiển thị comment mới
            return RedirectToPage(new { id = Id });
        }
        public async Task<IActionResult> OnPostDeleteCommentAsync(int commentId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();
            var comment = await _commentService.GetByIdAsync(commentId);
            if (comment == null || comment.AuthorId != userId) return Forbid();
            await _commentService.DeleteAsync(commentId);
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.Comment(comment);
            return RedirectToPage(new { id = Id });
        }
    }
}
