using Microsoft.AspNetCore.Mvc;
using SV22T1020082.BusinessLayers;

namespace SV22T1020082.Shop.Controllers
{
    /// <summary>
    /// Xử lý các thao tác với giỏ hàng: thêm, cập nhật, xóa sản phẩm và xóa toàn bộ giỏ
    /// </summary>
    public class CartController : Controller
    {
        private readonly ShoppingCartService _shoppingCart;

        public CartController(ShoppingCartService shoppingCart)
        {
            _shoppingCart = shoppingCart;
        }

        /// <summary>
        /// Hiển thị trang giỏ hàng với danh sách sản phẩm đã chọn
        /// </summary>
        /// <returns>View chứa danh sách sản phẩm trong giỏ</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var cartItems = _shoppingCart.GetCart();
            ViewBag.TotalAmount   = _shoppingCart.GetTotalAmount();
            ViewBag.TotalQuantity = _shoppingCart.GetTotalQuantity();
            return View(cartItems);
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng. Nếu sản phẩm đã tồn tại thì cộng thêm số lượng
        /// </summary>
        /// <param name="productId">Mã sản phẩm</param>
        /// <param name="quantity">Số lượng muốn thêm</param>
        /// <param name="buyNow">Nếu có giá trị sẽ chuyển hướng đến trang thanh toán ngay</param>
        /// <returns>JSON với trạng thái thành công/thất bại hoặc chuyển hướng nếu mua ngay</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string? buyNow = null)
        {
            if (productId <= 0 || quantity <= 0)
            {
                if (!string.IsNullOrEmpty(buyNow))
                    return RedirectToAction("Index", "Product");
                return Json(new { success = false, message = "Thông tin sản phẩm không hợp lệ." });
            }

            try
            {
                var product = await CatalogDataService.GetProductAsync(productId);
                if (product == null)
                {
                    if (!string.IsNullOrEmpty(buyNow))
                        return RedirectToAction("Index", "Product");
                    return Json(new { success = false, message = "Sản phẩm không tồn tại hoặc đã bị gỡ." });
                }

                _shoppingCart.AddToCart(
                    product.ProductID,
                    product.ProductName,
                    product.Photo ?? "nophoto.svg",
                    product.Unit ?? "",
                    quantity,
                    product.Price
                );

                if (!string.IsNullOrEmpty(buyNow))
                    return RedirectToAction("Checkout", "Order");

                return Json(new
                {
                    success       = true,
                    message       = $"Đã thêm \"{product.ProductName}\" vào giỏ hàng!",
                    totalQuantity = _shoppingCart.GetTotalQuantity()
                });
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(buyNow))
                    return RedirectToAction("Checkout", "Order");
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        /// <summary>
        /// Cập nhật số lượng của một sản phẩm trong giỏ hàng
        /// </summary>
        /// <param name="productId">Mã sản phẩm cần cập nhật</param>
        /// <param name="quantity">Số lượng mới</param>
        /// <returns>JSON với thông tin cập nhật thành công và các giá trị mới</returns>
        [HttpPost]
        public IActionResult UpdateCart(int productId, int quantity)
        {
            if (quantity < 1)
                return Json(new { success = false, message = "Số lượng phải ít nhất là 1." });

            try
            {
                bool updated = _shoppingCart.UpdateCart(productId, quantity);
                if (!updated)
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ." });

                var cartItem = _shoppingCart.GetCart().FirstOrDefault(x => x.ProductId == productId);

                return Json(new
                {
                    success       = true,
                    newQuantity   = cartItem?.Quantity ?? quantity,
                    itemTotal     = cartItem?.Amount ?? 0,
                    cartTotal     = _shoppingCart.GetTotalAmount(),
                    totalQuantity = _shoppingCart.GetTotalQuantity()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        /// <summary>
        /// Xóa một sản phẩm khỏi giỏ hàng
        /// </summary>
        /// <param name="productId">Mã sản phẩm cần xóa</param>
        /// <returns>JSON với trạng thái và thông tin giỏ hàng sau khi xóa</returns>
        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            try
            {
                bool removed = _shoppingCart.RemoveFromCart(productId);
                if (!removed)
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ." });

                return Json(new
                {
                    success       = true,
                    message       = "Đã xóa sản phẩm khỏi giỏ hàng.",
                    cartTotal     = _shoppingCart.GetTotalAmount(),
                    totalQuantity = _shoppingCart.GetTotalQuantity()
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        /// <summary>
        /// Xóa toàn bộ sản phẩm trong giỏ hàng
        /// </summary>
        /// <returns>JSON (nếu AJAX) hoặc chuyển hướng về trang giỏ hàng (nếu form thông thường)</returns>
        [HttpPost]
        public IActionResult ClearCart()
        {
            try
            {
                _shoppingCart.ClearCart();

                bool isAjaxRequest = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
                if (isAjaxRequest)
                    return Json(new { success = true, message = "Đã xóa toàn bộ giỏ hàng." });

                TempData["SuccessMessage"] = "Đã xóa toàn bộ giỏ hàng.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                bool isAjaxRequest = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
                if (isAjaxRequest)
                    return Json(new { success = false, message = $"Lỗi: {ex.Message}" });

                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
