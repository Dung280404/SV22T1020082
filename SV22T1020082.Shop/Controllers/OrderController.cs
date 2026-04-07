using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020082.BusinessLayers;
using SV22T1020082.Models.Common;
using SV22T1020082.Models.Sales;
using SV22T1020082.Shop.Models;

namespace SV22T1020082.Shop.Controllers
{
    /// <summary>
    /// Xử lý các chức năng liên quan đến đơn hàng của khách hàng: xem giỏ hàng, thanh toán, theo dõi và hủy đơn hàng
    /// </summary>
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ShoppingCartService _shoppingCart;

        public OrderController(ShoppingCartService shoppingCart)
        {
            _shoppingCart = shoppingCart;
        }

        /// <summary>
        /// Hiển thị trang thanh toán với thông tin giao hàng được điền sẵn từ hồ sơ khách hàng
        /// </summary>
        /// <returns>View chứa thông tin thanh toán hoặc chuyển hướng nếu giỏ hàng trống</returns>
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = _shoppingCart.GetCart();
            if (cart == null || cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống. Vui lòng thêm sản phẩm trước khi đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            try
            {
                int customerId = int.Parse(userData.CustomerId!);
                var customer   = await PartnerDataService.GetCustomerAsync(customerId);

                if (customer == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin khách hàng.";
                    return RedirectToAction("Index", "Home");
                }

                var model = new CheckoutViewModel
                {
                    CustomerId       = customer.CustomerID,
                    CustomerName    = customer.CustomerName,
                    Email            = customer.Email,
                    Phone            = customer.Phone,
                    DeliveryAddress  = customer.Address ?? "",
                    DeliveryProvince = customer.Province ?? ""
                };

                ViewBag.Cart        = cart;
                ViewBag.TotalAmount = _shoppingCart.GetTotalAmount();
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index", "Cart");
            }
        }

        /// <summary>
        /// Xử lý tạo đơn hàng từ giỏ hàng hiện tại và thông tin giao hàng
        /// </summary>
        /// <param name="model">Thông tin thanh toán và giao hàng</param>
        /// <returns>Chuyển hướng đến trang chi tiết đơn hàng nếu thành công</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cart = _shoppingCart.GetCart();

            if (!ModelState.IsValid)
            {
                ViewBag.Cart        = cart;
                ViewBag.TotalAmount = _shoppingCart.GetTotalAmount();
                return View(model);
            }

            if (cart == null || cart.Count == 0)
            {
                TempData["ErrorMessage"] = "Giỏ hàng đã trống.";
                return RedirectToAction("Index", "Cart");
            }

            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            try
            {
                int customerId = int.Parse(userData.CustomerId!);

                var order = new Order
                {
                    CustomerID       = customerId,
                    OrderTime        = DateTime.Now,
                    DeliveryProvince = model.DeliveryProvince.Trim(),
                    DeliveryAddress  = model.DeliveryAddress.Trim(),
                    Status           = OrderStatusEnum.New,
                    EmployeeID       = null,
                    AcceptTime       = null,
                    ShipperID        = null,
                    ShippedTime      = null,
                    FinishedTime     = null
                };

                int orderId = await SalesDataService.AddOrderAsync(order);
                if (orderId <= 0)
                {
                    ModelState.AddModelError("", "Không thể tạo đơn hàng. Vui lòng thử lại.");
                    ViewBag.Cart        = cart;
                    ViewBag.TotalAmount = _shoppingCart.GetTotalAmount();
                    return View(model);
                }

                foreach (var item in cart)
                {
                    await SalesDataService.AddOrderDetailAsync(new OrderDetail
                    {
                        OrderID   = orderId,
                        ProductID = item.ProductId,
                        Quantity  = item.Quantity,
                        SalePrice = item.Price
                    });
                }

                _shoppingCart.ClearCart();
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng của bạn là #{orderId}.";

                return RedirectToAction("OrderDetail", new { id = orderId });
            }
            catch (ArgumentException argEx)
            {
                ModelState.AddModelError("", argEx.Message);
                ViewBag.Cart        = cart;
                ViewBag.TotalAmount = _shoppingCart.GetTotalAmount();
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Lỗi: {ex.Message}");
                ViewBag.Cart        = cart;
                ViewBag.TotalAmount = _shoppingCart.GetTotalAmount();
                return View(model);
            }
        }

        /// <summary>
        /// Hiển thị danh sách đơn hàng của khách hàng với tùy chọn lọc theo trạng thái
        /// </summary>
        /// <param name="page">Số trang hiện tại</param>
        /// <param name="status">Trạng thái đơn hàng cần lọc (null = tất cả)</param>
        /// <returns>Danh sách đơn hàng có phân trang</returns>
        [HttpGet]
        public async Task<IActionResult> MyOrders(int page = 1, int? status = null)
        {
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            try
            {
                int customerId = int.Parse(userData.CustomerId!);
                if (page < 1) page = 1;

                var searchInput = new OrderSearchInput
                {
                    Page        = page,
                    PageSize    = 10,
                    CustomerID  = customerId,
                    Status      = status.HasValue ? (OrderStatusEnum)status.Value : 0,
                    SearchValue = "",
                    DateFrom    = null,
                    DateTo      = null
                };

                var orderResult = await SalesDataService.ListOrdersAsync(searchInput);

                var orderTotals = new Dictionary<int, decimal>();
                var detailTasks = orderResult.DataItems
                    .Select(async order =>
                    {
                        var details = await SalesDataService.ListOrderDetailsAsync(order.OrderID);
                        return (order.OrderID, Total: details.Sum(d => d.TotalPrice));
                    });

                foreach (var task in await Task.WhenAll(detailTasks))
                    orderTotals[task.OrderID] = task.Total;

                ViewBag.OrderTotals   = orderTotals;
                ViewBag.CurrentPage   = page;
                ViewBag.TotalPages    = orderResult.PageCount;
                ViewBag.CurrentStatus = status;

                return View(orderResult.DataItems);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return View(new List<OrderViewInfo>());
            }
        }

        /// <summary>
        /// Hiển thị chi tiết một đơn hàng cụ thể của khách hàng
        /// </summary>
        /// <param name="id">Mã đơn hàng</param>
        /// <returns>Chi tiết đơn hàng hoặc chuyển hướng nếu không tìm thấy</returns>
        [HttpGet]
        public async Task<IActionResult> OrderDetail(int id)
        {
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            try
            {
                var order = await SalesDataService.GetOrderAsync(id);

                if (order == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                    return RedirectToAction("MyOrders");
                }

                if (order.CustomerID?.ToString() != userData.CustomerId)
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền xem đơn hàng này.";
                    return RedirectToAction("MyOrders");
                }

                var orderDetails = await SalesDataService.ListOrderDetailsAsync(id);
                ViewBag.OrderDetails = orderDetails;
                ViewBag.TotalAmount  = orderDetails.Sum(d => d.TotalPrice);

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("MyOrders");
            }
        }

        /// <summary>
        /// Hủy một đơn hàng (chỉ áp dụng khi đơn hàng đang ở trạng thái "Chờ duyệt")
        /// </summary>
        /// <param name="orderId">Mã đơn hàng cần hủy</param>
        /// <returns>JSON với trạng thái thành công/thất bại</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var userData = User.GetUserData();
            if (userData == null) return RedirectToAction("Login", "Account");

            try
            {
                var order = await SalesDataService.GetOrderAsync(orderId);

                if (order == null)
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng." });

                if (order.CustomerID?.ToString() != userData.CustomerId)
                    return Json(new { success = false, message = "Bạn không có quyền hủy đơn hàng này." });

                if (order.Status != OrderStatusEnum.New)
                    return Json(new { success = false, message = "Chỉ có thể hủy đơn hàng khi đang ở trạng thái Chờ duyệt." });

                var orderToUpdate = new Order
                {
                    OrderID          = order.OrderID,
                    CustomerID       = order.CustomerID,
                    OrderTime        = order.OrderTime,
                    DeliveryProvince = order.DeliveryProvince,
                    DeliveryAddress  = order.DeliveryAddress,
                    EmployeeID       = order.EmployeeID,
                    AcceptTime       = order.AcceptTime,
                    ShipperID        = order.ShipperID,
                    ShippedTime      = order.ShippedTime,
                    FinishedTime     = order.FinishedTime,
                    Status           = OrderStatusEnum.Cancelled
                };

                bool success = await SalesDataService.UpdateOrderAsync(orderToUpdate);

                if (success)
                    return Json(new { success = true, message = "Đơn hàng đã được hủy thành công." });

                return Json(new { success = false, message = "Không thể hủy đơn hàng. Vui lòng thử lại." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }
    }
}
