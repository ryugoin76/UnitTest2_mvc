using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Xml.Linq;
using UnitTest2_mvc.Models;

//1.HomeController.IndexアクションのGETリクエストでビューが正しく返るかをテスト
//2.HomeController.SecondアクションのPOSTリクエストで、正しいモデルが渡された場合にViewBag.messageが正しくセットされるかをテスト
//3.モデルバリデーション（name, tel, mailが空や不正な場合）のテスト
//4.Index.cshtmlビューにname, tel, mailの入力欄が存在するかをテスト
//5.Index.cshtmlビューに送信ボタンが存在するかをテスト

namespace UnitTest2_mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var msg = "こんにちは、お名前、電話、メールアドレスを教えてください！";

            ViewBag.message = msg;
            return View(new InputViewModel());

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public ActionResult Index(InputViewModel model)
        {
            if (ModelState.IsValid)
            {
                // バリデーション成功 → Bページへリダイレクト
                return RedirectToAction("second", model);
            }

            // バリデーション失敗 → 再表示（エラーメッセージ付き）
            return View(model);
        }


        [HttpGet]
        public ActionResult Second(InputViewModel model)
        {
            return View(model);
        }

        [HttpPost]
        public ActionResult BackToIndex()
        {
            return RedirectToAction("Index"); // GET Index() を呼び出す
        }

    }
}
