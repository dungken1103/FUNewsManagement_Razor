using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repo;
        private readonly INotificationService _notifier;
        private readonly IReportService _dashboardService;

        // ✅ Constructor phải nhận cả notifier
        public AccountService(IAccountRepository repo, INotificationService notifier, IReportService dashboardService)
        {
            _repo = repo;
            _notifier = notifier;
            _dashboardService = dashboardService;
        }

        public async Task<SystemAccount?> AuthenticateAsync(string email, string password)
        {
            return await _repo.LoginAsync(email, password);
        }

        public async Task<IEnumerable<SystemAccount>> SearchAsync(string? nameOrEmail, int? role)
        {
            var all = await _repo.GetAllAsync();
            var q = all.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameOrEmail))
            {
                q = q.Where(a =>
                    (a.AccountName ?? string.Empty).Contains(nameOrEmail, StringComparison.OrdinalIgnoreCase)
                    || (a.AccountEmail ?? string.Empty).Contains(nameOrEmail, StringComparison.OrdinalIgnoreCase));
            }

            if (role.HasValue)
            {
                q = q.Where(a => a.AccountRole == role.Value);
            }

            return q.ToList();
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<SystemAccount?> GetByIdAsync(short id) => await _repo.GetByIdAsync(id);

        public async Task AddAsync(SystemAccount account)
        {
            await _repo.AddAsync(account);
            await _repo.SaveAsync();

            // ✅ Notify
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.Account(account);
            await _notifier.SendNotificationAsync("Admin has added new account");
            //await _notifier.NotiAccountToStaff($"Tài khoản '{account.AccountName}' đã được tạo.");

        }

        public async Task UpdateAsync(SystemAccount account)
        {
            if (await EmailExistsAsync(account.AccountEmail, account.AccountId))
                throw new InvalidOperationException("Email already exists for another account.");

            var existingAccount = await _repo.GetByIdAsync(account.AccountId);
            if (existingAccount != null)
            {
                existingAccount.AccountName = account.AccountName;
                existingAccount.AccountEmail = account.AccountEmail;
                existingAccount.AccountRole = account.AccountRole;

                _repo.Update(existingAccount);
                await _repo.SaveAsync();

                // ✅ Notify
                await _notifier.SendNotificationAsync($"Tài khoản '{account.AccountName}' đã được cập nhật.");
                await _notifier.Account(existingAccount);
            }
            else
            {
                throw new InvalidOperationException("Account not found.");
            }
        }

        public async Task DeleteAsync(short id)
        {
            var acc = await _repo.GetByIdAsync(id);
            if (acc == null)
            {
                return;
            }    
               

            if (!await _repo.CanDeleteAsync(id))
                throw new InvalidOperationException("Cannot delete account that has created articles.");

            _repo.Delete(acc);
            await _repo.SaveAsync();

            // ✅ Notify
            //await _notifier.AccountDeleted(acc.AccountId);
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.ForceLogout(acc.AccountId);
            await _notifier.SendNotificationAsync($"Tài khoản '{acc.AccountName}' đã bị xóa.");
        }

        public async Task ChangePasswordAsync(short accountId, string currentPassword, string newPassword)
        {
            var acc = await _repo.GetByIdAsync(accountId);
            if (acc == null) throw new InvalidOperationException("Account not found.");
            if (acc.AccountPassword != currentPassword) throw new InvalidOperationException("Current password is incorrect.");

            acc.AccountPassword = newPassword;
            _repo.Update(acc);
            await _repo.SaveAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, short? excludeId = null)
        {
            var e = await _repo.GetByEmailAsync(email);
            if (e == null) return false;
            if (excludeId.HasValue && e.AccountId == excludeId.Value) return false;
            return true;
        }
    }
}
