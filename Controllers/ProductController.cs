using Microsoft.AspNetCore.Mvc;

namespace Buoi2.Controllers
{
    public class ProductController: Controller
    {
        public IActionResult Detail (int id)
        {
            if (id == null)
            {
                return Content("Lỗi: Bạn chưa nhập ID sản phẩm trên đường link!");
            }

            ViewBag.Detail = id;
            return View("Detail");
           
        }

        public IActionResult Category(string name)
        {

            if (string.IsNullOrEmpty(name))
            {
                return Content("Lỗi: Bạn chưa nhập tên Category!");
            }

            ViewBag.Category = name;
            return View("Category");
        }
    }
}
