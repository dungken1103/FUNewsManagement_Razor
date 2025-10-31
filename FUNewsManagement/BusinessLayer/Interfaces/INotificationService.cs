using System.Threading.Tasks;

namespace BusinessLayer.Interfaces
{

    public interface INotificationService
    {
        Task SendNotificationAsync(string message);
        Task Account(DataAccessLayer.Models.SystemAccount account);
        Task NotiAccountToStaff(string message);
        Task AccountDeleted(short id);
        Task ForceLogout(short id);
        Task News(DataAccessLayer.Models.NewsArticle news);
        Task NewsDeleted(string id);
        Task Category(DataAccessLayer.Models.Category category);
        Task CategoryDeleted(short id);
        Task Comment(DataAccessLayer.Models.Comment comment);
        Task CommentDeleted(int id);
        Task Tag(DataAccessLayer.Models.Tag tag, string action);
        Task TagDeleted(short id);

        Task DashboardUpdate(object summary);

    }
}
