using Microsoft.AspNetCore.Mvc;

namespace Buoi2.Controllers
{
    public class StudentController : Controller
    {
        public class StudentModel
        {
            public string Major { get; set; }
        }
        public IActionResult Infor ()
        {
            ViewBag.Infor = "Nguyễn Văn A";
            ViewData["Age"] = 20;

            // Yêu cầu 3: Major dùng Model
            var std = new StudentModel { Major = "CNTT" };

            // Trả Model về cho View
            return View(std);
        }
    }
}
