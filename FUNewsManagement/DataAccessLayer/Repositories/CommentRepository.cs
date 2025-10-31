using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly FUNewsManagementContext _context;

        public CommentRepository(FUNewsManagementContext context)
        {
            _context = context;
        }

        public async Task<List<Comment>> GetByNewsIdAsync(string newsArticleId)
        {
            return await _context.Comments
                .Include(c => c.Author)
                .Where(c => c.NewsArticleId == newsArticleId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task AddAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }
    }
}
