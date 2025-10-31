using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PresentationLayer.Pages.Accounts
{
    public class IndexModel : PageModel
    {
        private readonly IAccountService _accountService;
        private readonly INotificationService _notifier;
        private readonly IHubContext<NotificationHub> _hub;
        public List<SystemAccount> Accounts { get; set; } = new();

        [BindProperty]
        public SystemAccount Account { get; set; } = new();

        public IndexModel(IAccountService accountService, INotificationService notifier)
        {
            _accountService = accountService;
            _notifier = notifier;
        }

        public async Task OnGetAsync()
        {
            Accounts = (List<SystemAccount>)await _accountService.GetAllAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (await _accountService.EmailExistsAsync(Account.AccountEmail ?? string.Empty))
            {
                TempData["ToastMessage"] = "Email đã tồn tại";
                TempData["ToastType"] = "error";
                return RedirectToPage( new { openCreate = true });
            }
            var allAccounts = await _accountService.GetAllAsync();
            short nextId = (short)((allAccounts?.OrderByDescending(a => a.AccountId).FirstOrDefault()?.AccountId ?? 0) + 1);
            Account.AccountId = nextId;
            string message = "Admin has added a new account";

            await _accountService.AddAsync(Account);
            //await _notifier.NotiAccountToStaff(message);
            await _notifier.SendNotificationAsync(message);
            await _notifier.Account(Account);
            TempData["ToastMessage"] = "✅ Đã thêm tài khoản thành công!";
            TempData["ToastType"] = "success";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostEditAsync()
        {
            if (!ModelState.IsValid) return Page();
            var existing = await _accountService.GetByIdAsync(Account.AccountId);
            if (existing == null) return NotFound();

            // Kiểm tra email duplicate
            if (await _accountService.EmailExistsAsync(Account.AccountEmail ?? string.Empty, Account.AccountId))
            {
                TempData["ToastMessage"] = "Email đã tồn tại";
                TempData["ToastType"] = "error";
                return RedirectToPage(nameof(Index));
            }

            // Cập nhật từng trường (giữ password cũ)
            existing.AccountName = Account.AccountName;
            existing.AccountEmail = Account.AccountEmail;
            existing.AccountRole = Account.AccountRole;
            TempData["ToastMessage"] = "✏️ Admin đã cập nhật tài khoản!";
            TempData["ToastType"] = "info";
            await _accountService.UpdateAsync(existing);
            await _notifier.Account(existing);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(short id)
        {
            await _accountService.DeleteAsync(id);
            await _notifier.AccountDeleted(id);
            await _notifier.ForceLogout(id);
            return RedirectToPage();
        }
        public async Task<IActionResult> OnPostChangePasswordAsync(short id, string currentPassword, string newPassword)
        {
            var account = await _accountService.GetByIdAsync(id);
            if (account == null)
            {
                TempData["ToastMessage"] = "❌ Không tìm thấy tài khoản.";
                TempData["ToastType"] = "error";
                return RedirectToPage();
            }

            if (account.AccountPassword != currentPassword)
            {
                TempData["ToastMessage"] = "⚠️ Mật khẩu hiện tại không đúng!";
                TempData["ToastType"] = "warning";
                return RedirectToPage();
            }

            account.AccountPassword = newPassword;
            await _accountService.UpdateAsync(account);

            TempData["ToastMessage"] = "🔑 Đổi mật khẩu thành công!";
            TempData["ToastType"] = "success";
            return RedirectToPage();
        }

    }
}
