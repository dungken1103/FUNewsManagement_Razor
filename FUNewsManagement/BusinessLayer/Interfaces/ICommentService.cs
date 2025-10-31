using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessLayer.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<Comment>> GetByArticleIdAsync(string articleId);
        Task<IEnumerable<Comment>> GetByAuthorIdAsync(short authorId);
        Task<Comment?> GetByIdAsync(int id);
        Task AddAsync(Comment comment);
        Task DeleteAsync(int id);
        Task AddCommentAsync(Comment comment);
        Task<List<Comment>> GetByNewsIdAsync(string newsArticleId);
        Task<List<Comment>> GetCommentsByNewsIdAsync(string newsArticleId);
    }
}
