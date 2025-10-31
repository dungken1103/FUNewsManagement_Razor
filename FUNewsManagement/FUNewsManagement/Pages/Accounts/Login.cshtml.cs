using BusinessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace FUNewsManagement.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAccountService _accountService;
        private readonly IConfiguration _config;

        public LoginModel(IAccountService accountService, IConfiguration config)
        {
            _accountService = accountService;
            _config = config;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Hiển thị form đăng nhập
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Vui lòng nhập đầy đủ thông tin.";
                return Page();
            }

            // 🔹 1. Thử xác thực qua database
            var user = await _accountService.AuthenticateAsync(Email, Password);

            // 🔹 2. Nếu không có trong DB, thử kiểm tra admin account trong appsettings.json
            if (user == null)
            {
                var adminEmail = _config["AdminAccount:Email"];
                var adminPassword = _config["AdminAccount:Password"];

                if (!string.IsNullOrEmpty(adminEmail) &&
                    !string.IsNullOrEmpty(adminPassword) &&
                    string.Equals(Email, adminEmail, StringComparison.OrdinalIgnoreCase) &&
                    Password == adminPassword)
                {
                    user = new SystemAccount
                    {
                        AccountId = 0,
                        AccountEmail = adminEmail,
                        AccountName = "Administrator",
                        AccountRole = 0 // 0 = Admin
                    };
                }
            }

            if (user == null)
            {
                ErrorMessage = "Email hoặc mật khẩu không đúng!";
                return Page();
            }

            // 🔹 3. Tạo Claims và đăng nhập bằng Cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.AccountEmail ?? string.Empty),
                new Claim("UserId", user.AccountId.ToString())
            };

            string roleName = user.AccountRole switch
            {
                1 => "Staff",
                2 => "Lecturer",
                _ => "Admin"
            };
            claims.Add(new Claim(ClaimTypes.Role, roleName));

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal);

            // 🔹 4. Lưu thông tin vào Session
            HttpContext.Session.SetInt32("UserId", user.AccountId);
            HttpContext.Session.SetInt32("Role", user.AccountRole ?? 0);

            // 🔹 5. Chuyển hướng về trang chủ
            return RedirectToPage("/Index");
        }
    }
}
