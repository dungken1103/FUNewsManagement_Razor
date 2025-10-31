using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;
using BusinessLayer.Interfaces;
using DataAccessLayer.Models;

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hub;

    public NotificationService(IHubContext<NotificationHub> hub)
    {
        _hub = hub;
    }

    public async Task SendNotificationAsync(string message)
    {
        await _hub.Clients.All.SendAsync("ReceiveNotification", message);
    }

    public async Task Account(SystemAccount account)
    {
        await _hub.Clients.All.SendAsync("ReceiveAccount", account);
    }
    public async Task NotiAccountToStaff(string message)
    {
        message = "Admin has added a new account";
        await _hub.Clients.Group("Staffs").SendAsync("ReceiveNotification", message);
    }
    public async Task AccountDeleted(short id)
    {
        await _hub.Clients.All.SendAsync("ReceiveAccountDeleted", id);
    }
    public async Task ForceLogout(short id)
    {
        await _hub.Clients.All.SendAsync("ReceiveForceLogoutByAdmin", id);
    }
    public async Task News(NewsArticle news)
    {
        string html = $@"
<tr data-id='{news.NewsArticleId}'>
    <td>{news.NewsTitle}</td>
    <td>{news.Category?.CategoryName}</td>
    <td>{(news.NewsStatus == true ? "Active" : "Inactive")}</td>
    <td>
        <button class='btn btn-sm btn-warning' data-id='{news.NewsArticleId}'>Duplicate</button>
        <button class='btn btn-sm btn-primary' data-id='{news.NewsArticleId}'>Edit</button>
        <button class='btn btn-sm btn-danger' data-id='{news.NewsArticleId}'>Delete</button>
    </td>
</tr>";

        await _hub.Clients.All
            .SendAsync("ReceiveNews", new { newsArticleId = news.NewsArticleId, html });
    }

    public async Task NewsDeleted(string id)
    {
        await _hub.Clients.All.SendAsync("ReceiveNewsDeleted", id);
    }
    public async Task Category(Category category)
    {
        string html = $@"
<tr data-id='{category.CategoryId}'>
    <td>{category.CategoryId}</td>
    <td class='name'>{category.CategoryName}</td>
    <td class='description'>{category.CategoryDesciption}</td>
    <td class='active'>{(category.IsActive == true ? "Hoạt động" : "Không hoạt động")}</td>
    <td>0</td>
    <td>
        <button class='btn btn-sm btn-warning'
                data-bs-toggle='modal'
                data-bs-target='#editModal'
                data-id='{category.CategoryId}'
                data-name='{category.CategoryName}'
                data-desc='{category.CategoryDesciption}'
                data-active='{category.IsActive}'>
            Sửa
        </button>
        <form method='post' asp-page-handler='Delete' class='d-inline'>
            <input type='hidden' name='id' value='{category.CategoryId}' />
            <button type='submit' class='btn btn-sm btn-danger'>
                Xóa
            </button>
        </form>
    </td>
</tr>";

        await _hub.Clients.All.SendAsync("ReceiveCategory", new
        {
            categoryId = category.CategoryId,
            html
        });
    }

    public async Task CategoryDeleted(short id)
        => await _hub.Clients.All.SendAsync("ReceiveCategoryDeleted", id);

    public async Task Comment(Comment comment)
    {
        var payload = new
        {
            id = comment.CommentId,
            newsId = comment.NewsArticleId,
            author = comment.Author?.AccountName ?? "Anonymous",
            content = comment.Content,
            created = comment.CreatedDate?.ToString("dd/MM/yyyy HH:mm")
        };

        await _hub.Clients.All.SendAsync("ReceiveComment", payload);
    }
    public async Task CommentDeleted(int id)
    {
        await _hub.Clients.All.SendAsync("ReceiveCommentDeleted", id);
    }
    public async Task Tag(Tag tag, string action)
    {
        await _hub.Clients.All.SendAsync("ReceiveTag", action, tag);
    }

    public async Task TagDeleted(short id)
    {
        await _hub.Clients.All.SendAsync("ReceiveTag", "delete", new { TagId = id });
    }
    public async Task DashboardUpdate(object summary)
    {
        await _hub.Clients.All.SendAsync("ReceiveDashboard", summary);
    }


}
