using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020082.BusinessLayers;
using SV22T1020082.Models.Common;
using SV22T1020082.Models.Partner;
using System.Text.RegularExpressions;

namespace SV22T1020082.Admin.Controllers
{
    /// <summary>
    /// Các chức năng quản lý dữ liệu liên quan đến khách hàng
    /// </summary>
    [Authorize]
    public class CustomerController : Controller
    {
        private const int PAGESIZE = 10;
        private const string CUSTOMER_SEARCH = "CustomerSearchInput";

        /// <summary>
        /// Nhập đầu vào tìm kiếm và hiển thị danh sách khách hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = ApplicationContext.PageSize,
                SearchValue = ""
            };
            return View(input);
        }
        /// <summary>
        /// Tìm kiếm và trả lời kết quả
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListCustomerAsync(input);
            ApplicationContext.SetSessionData(CUSTOMER_SEARCH, input);
            return View(result);
        }

        /// <summary>
        /// Bổ sung một khách hàng mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            var model = new Customer()
            {
                CustomerID = 0
            };
            return View("Edit", model);
        }
        /// <summary>
        /// Cập nhật thông tin một khách hàng
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
        /// <summary>
        /// Lưu dữ liệu khách hàng vào cơ sở dữ liệu (bổ sung / cập nhật)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";

                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                else if (!IsValidEmail(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không đúng định dạng");
                else if (!(await PartnerDataService.ValidateCustomerEmailAsync(data.Email, data.CustomerID)))
                {
                    ModelState.AddModelError(nameof(data.Email), "Email đã có người sử dụng");
                }

                if (string.IsNullOrEmpty(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh thành");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                if (string.IsNullOrEmpty(data.ContactName))
                    data.ContactName = data.CustomerName;
                if (string.IsNullOrEmpty(data.Phone))
                    data.Phone = "";
                if (string.IsNullOrEmpty(data.Address))
                    data.Address = "";

                if (data.CustomerID == 0)
                {
                    await PartnerDataService.AddCustomerAsync(data);
                    TempData["SuccessMessage"] = "Bổ sung khách hàng thành công";
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);
                    TempData["SuccessMessage"] = "Cập nhật khách hàng thành công";
                }
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("Error", "Hệ thống đang bận, vui lòng thử lại sau");
                return View("Edit", data);
            }


        }
        /// <summary>
        /// Xóa một khách hàng
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteCustomerAsync(id);
                TempData["SuccessMessage"] = "Xóa khách hàng thành công";
                return RedirectToAction("Index");
            }

            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !(await PartnerDataService.IsUsedCustomerAsync(id));

            return View(model);
        }

        /// <summary>
        /// Thay đổi mật khẩu của một khách hàng
        /// </summary>
        /// <param name="id">Mã của khách hàng cần đổi mật khẩu</param>
        /// <returns></returns>
        public async Task<IActionResult> ChangePassword(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCustomerPassword(int id, string newPassword, string confirmPassword)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("NewPassword", "Vui lòng nhập mật khẩu mới");
            else if (newPassword != confirmPassword)
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp");

            if (!ModelState.IsValid)
                return View("ChangePassword", model);

            try
            {
                string hashedPassword = CryptHelper.HashMD5(newPassword);
                await SecurityDataService.ChangeCustomerPasswordAsync(model.Email, hashedPassword);
                
                TempData["SuccessMessage"] = "Đổi mật khẩu khách hàng thành công";
                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError(string.Empty, "Đổi mật khẩu không thành công. Vui lòng thử lại.");
                return View("ChangePassword", model);
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}