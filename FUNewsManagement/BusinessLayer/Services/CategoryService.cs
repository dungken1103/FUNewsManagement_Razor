using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repo;
        private readonly INotificationService _notifier;
        private readonly IReportService _dashboardService;
        public CategoryService(ICategoryRepository repo, INotificationService notification, IReportService dashboardService) 
        { 
            _repo = repo; 
            _notifier = notification;
            _dashboardService = dashboardService;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Category?> GetByIdAsync(short id) => await _repo.GetByIdAsync(id);

        public async Task AddAsync(Category cat)
        {
            await _repo.AddAsync(cat);
            await _repo.SaveAsync();
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.Category(cat);
        }

        public async Task UpdateAsync(Category cat)
        {
            _repo.Update(cat);
            await _repo.SaveAsync();
            await _notifier.Category(cat);
        }

        public async Task DeleteAsync(short id)
        {
            if (!await _repo.CanDeleteAsync(id))
                throw new InvalidOperationException("Cannot delete category used in articles.");
            await _repo.DeleteAsync(id);
            await _repo.SaveAsync();
            await _notifier.DashboardUpdate(await _dashboardService.GetSummaryAsync());
            await _notifier.CategoryDeleted(id);
        }

        public async Task<IEnumerable<Category>> SearchAsync(string? q)
        {
            var all = await _repo.GetAllAsync();
            if (string.IsNullOrWhiteSpace(q)) return all;
            return all.Where(c => c.CategoryName.Contains(q, StringComparison.OrdinalIgnoreCase)
                || c.CategoryDesciption.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<IEnumerable<object>> GetCountsPerCategoryAsync()
        {
            // Use context via repository implementation - repository doesn't expose context so use GetAll and counts in memory
            var all = await _repo.GetAllAsync();
            var counts = all.Select(c => new { c.CategoryId, c.CategoryName, Count = c.NewsArticles?.Count ?? 0 });
            return counts.Cast<object>().ToList();
        }

    }
}