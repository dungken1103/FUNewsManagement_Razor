using BusinessLayer.Interfaces;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _repo;
        private readonly FUNewsManagementContext _context ;
        private readonly INotificationService _notifier;
        private readonly IReportService _dashboardService;
        public CommentService(ICommentRepository repo, FUNewsManagementContext context, INotificationService notifier, IReportService dashboardService)
        {
            _repo = repo;
            _context = context;
            _notifier = notifier;
            _dashboardService = dashboardService;
        }
        public async Task<Comment?> GetByIdAsync(int id)
        {
            throw new System.NotImplementedException();
        }
        public async Task<List<Comment>> GetCommentsByNewsIdAsync(string newsId)
        {
            return await _context.Comments
                .Where(c => c.NewsArticleId == newsId)
                .Include(c => c.Author) 
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Comment>> GetByArticleIdAsync(string articleId)
        {
            throw new System.NotImplementedException();
        }
        public async Task<IEnumerable<Comment>> GetByAuthorIdAsync(short authorId)
        {
            throw new System.NotImplementedException();
        }
        public async Task AddAsync(Comment comment)
        {
            throw new System.NotImplementedException();
        }
        public async Task DeleteAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public async Task<List<Comment>> GetByNewsIdAsync(string newsArticleId)
        {
            return await _repo.GetByNewsIdAsync(newsArticleId);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            await _repo.AddAsync(comment);
            await _context.Entry(comment).Reference(c => c.Author).LoadAsync();
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.SendNotificationAsync("New comment added.");
            await _notifier.Comment(comment);
        }
    }
}
