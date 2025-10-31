using DataAccessLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        Task<List<Comment>> GetByNewsIdAsync(string newsArticleId);
        Task AddAsync(Comment comment);
    }
}
