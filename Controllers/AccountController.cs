using Microsoft.AspNetCore.Mvc;

namespace Buoi2.Controllers
    {
        public class AccountController : Controller
        {
            // 1. [HttpGet]: Chạy khi người dùng gõ URL /Account/Login trên trình duyệt
            // Nhiệm vụ: Chỉ dùng để "hiển thị" cái form trống ra màn hình
            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }

            // 2. [HttpPost]: Chạy khi người dùng bấm nút "Submit" ở trên form
            // Nhiệm vụ: Nhận dữ liệu và kiểm tra đúng/sai
            [HttpPost]
            public IActionResult Login(string username, string password)
            {
                // Kiểm tra điều kiện đăng nhập
                if (username == "admin" && password == "123")
                {
                    // Nếu đúng: Trả về chữ Login success
                    return Content("Login success");
                }
                else
                {
                    // Nếu sai: Trả về chữ Login failed
                    return Content("Login failed");
                }
            }
        }
    }
