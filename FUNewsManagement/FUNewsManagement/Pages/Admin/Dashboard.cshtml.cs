using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ClosedXML.Excel;
using System.IO;


namespace PresentationLayer.Pages.Admin
{
    public class DashboardModel : PageModel
    {
        private readonly IReportService _dashboardService;

        public DashboardModel(IReportService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public Report Summary { get; set; }

        public async Task OnGetAsync()
        {
            Summary = await _dashboardService.GetSummaryAsync();
        }
        public async Task<FileResult> OnGetExportExcel()
        {
            var summary = await _dashboardService.GetSummaryAsync();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Dashboard Summary");
                ws.Cell(1, 1).Value = "Metric";
                ws.Cell(1, 2).Value = "Count";

                ws.Cell(2, 1).Value = "News";
                ws.Cell(2, 2).Value = summary.News;

                ws.Cell(3, 1).Value = "Categories";
                ws.Cell(3, 2).Value = summary.Categories;

                ws.Cell(4, 1).Value = "Comments";
                ws.Cell(4, 2).Value = summary.Comments;

                ws.Cell(5, 1).Value = "Accounts";
                ws.Cell(5, 2).Value = summary.Accounts;

                ws.Cell(6, 1).Value = "Tags";
                ws.Cell(6, 2).Value = summary.Tags;

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return File(content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "DashboardSummary.xlsx");
                }
            }
        }
    }
}
