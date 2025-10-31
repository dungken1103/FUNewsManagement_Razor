using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

namespace PresentationLayer.Hubs
{
    public class NotificationHub : Hub
    {
        // Optional: override connection events
        private static readonly ConcurrentDictionary<short, string> UserConnections = new();
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }
        public async Task RegisterPage(string page)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, page);
        }

        public async Task UnregisterPage(string page)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, page);
        }
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }
        public async Task SendNews(object news)
        {
            await Clients.All.SendAsync("ReceiveNews", news);
        }
        public async Task SendNewsDeleted(int id)
        {
            await Clients.All.SendAsync("ReceiveNewsDeleted", id);
        }
        public async Task SendCategoryUpdate(int categoryId, string html)
        {
            await Clients.All.SendAsync("ReceiveCategory", new { categoryId, html });
        }

        public async Task SendCategoryDeleted(short categoryId)
        {
            await Clients.All.SendAsync("ReceiveCategoryDeleted", categoryId);
        }
        public async Task SendComment(object comment)
        {
            await Clients.All.SendAsync("ReceiveComment", comment);
        }
        public async Task SendCommentDeleted(int id)
        {
            await Clients.All.SendAsync("ReceiveCommentDeleted", id);
        }
        public async Task SendTag(object tag)
        {
            await Clients.All.SendAsync("ReceiveTag", tag);
        }
        public async Task SendTagDeleted(short id)
        {
            await Clients.All.SendAsync("ReceiveTagDeleted", id);
        }
        public async Task SendAccount(object account)
        {
            await Clients.All.SendAsync("ReceiveAccount", account);
        }
        public async Task SendAccountDeleted(short id)
        {
            await Clients.All.SendAsync("ReceiveAccountDeleted", id);
        }
        public async Task DashboardUpdate(object summary)
        {
            await Clients.All.SendAsync("ReceiveDashboard", summary);
        }

        public async Task RegisterUser(short accountId)
        {
            var httpContext = Context.GetHttpContext();
            var path = httpContext.Request.Headers["Referer"].ToString().ToLower();

            if (path.Contains("/news/index"))
                await Groups.AddToGroupAsync(Context.ConnectionId, "/news/index");
        }
        public async Task RegisterNewsPage()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "/news/index");
        }


        public async Task ForceLogout(short accountId)
        {
            if (UserConnections.TryGetValue(accountId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveForceLogoutByAdmin", accountId);
                UserConnections.TryRemove(accountId, out _); // cleanup
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = UserConnections.FirstOrDefault(x => x.Value == Context.ConnectionId);
            if (!user.Equals(default(KeyValuePair<short, string>)))
            {
                UserConnections.TryRemove(user.Key, out _);
            }
            await base.OnDisconnectedAsync(exception);
        }
        public async Task RegisterRole(string role)
        {
            if (string.IsNullOrEmpty(role)) return;

            var normalized = role.ToLower();
            if (normalized == "admin")
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");
            else if (normalized == "staff")
                await Groups.AddToGroupAsync(Context.ConnectionId, "Staffs");
        }
    }
}
