using BusinessLayer.Interfaces;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;


public class ReportService : IReportService
{
    private readonly FUNewsManagementContext _context;

    public ReportService(FUNewsManagementContext context)
    {
        _context = context;
    }

    public async Task<Report> GetSummaryAsync()
    {
        var report = new Report
        {
            Categories = await _context.Categories.CountAsync(),
            News = await _context.NewsArticles.CountAsync(),
            Comments = await _context.Comments.CountAsync(),
            Accounts = await _context.SystemAccounts.CountAsync(),
            Tags = await _context.Tags.CountAsync()
        };

        return report;
    }
}
