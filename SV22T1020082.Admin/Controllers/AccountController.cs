using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020082.BusinessLayers;

namespace SV22T1020082.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến tài khoản
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        /// <summary>
        /// Đăng nhập — hiển thị form đăng nhập (GET)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]

        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đăng nhập — xác thực tài khoản và cấp cookie (POST)
        /// </summary>
        [HttpPost]
        [AllowAnonymous]

        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ email và mật khẩu.");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);

            var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(username, hashedPassword);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View();
            }

            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = string.IsNullOrWhiteSpace(userAccount.RoleNames)
                    ? new List<string> { WebUserRoles.Sales }
                    : userAccount.RoleNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
            };

            var principal = userData.CreatePrincipal();
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất — xóa session và cookie
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản admin
        /// </summary>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
                ModelState.AddModelError("CurrentPassword", "Vui lòng nhập mật khẩu hiện tại");
            
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("NewPassword", "Vui lòng nhập mật khẩu mới");
            else if (newPassword != confirmPassword)
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp");

            if (!ModelState.IsValid)
                return View();

            try
            {
                var user = User.GetUserData();
                if (user == null || string.IsNullOrWhiteSpace(user.Email))
                {
                    ModelState.AddModelError(string.Empty, "Không xác định được tài khoản.");
                    return View();
                }

                string hashedCurrentPassword = CryptHelper.HashMD5(currentPassword);
                var userAccount = await SecurityDataService.AuthorizeEmployeeAsync(user.Email, hashedCurrentPassword);

                if (userAccount == null)
                {
                    ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không đúng");
                    return View();
                }

                string hashedNewPassword = CryptHelper.HashMD5(newPassword);
                await SecurityDataService.ChangeEmployeePasswordAsync(user.Email, hashedNewPassword);

                TempData["SuccessMessage"] = "Đổi mật khẩu thành công";
                return RedirectToAction("Index", "Home");
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Đổi mật khẩu không thành công. Vui lòng thử lại.");
                return View();
            }
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}