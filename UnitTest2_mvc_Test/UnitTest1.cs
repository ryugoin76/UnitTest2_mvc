using UnitTest2_mvc.Controllers;    
using UnitTest2_mvc.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Xunit;

using Moq;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;

//コントローラー
//1.HomeController.IndexアクションのGETリクエストでビューが正しく返るかをテスト
//2.HomeController.IndexアクションのPOSTリクエストで、正しいモデルが渡された場合にリダイレクトされるかをテスト
//3.HomeController.IndexアクションのPOSTリクエストで、Nameがブランクの場合に、入力画面に戻るかをテスト

//ビュー
//4.Index.cshtmlビューにName, Phone, EMailの入力欄が存在するかをテスト
//5.Index.cshtmlビューに送信ボタンが存在するかをテスト

namespace UnitTest2_mvc_Test
{
    public class HomeControllerTests
    {
        // 手で追加・修正
        private readonly Mock<ILogger<HomeController>> _mockLogger;
        public HomeControllerTests()
        {
            // テストクラスのコンストラクタで初期化（全テストで使える）
            _mockLogger = new Mock<ILogger<HomeController>>();
        }

        [Fact]
        public void Index_Returns_ViewResult_With_Model()
        {
            // Arrange
            var controller = new HomeController(_mockLogger.Object);

            // Act
            var result = controller.Index() as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.IsType<InputViewModel>(result.Model);
        }

        [Fact]
        public void Index_ValidModel_RedirectsToSecond()
        {
            // Arrange
            var controller = new HomeController(_mockLogger.Object);
            var model = new InputViewModel { Name = "Suzuki", Phone = "090-1234-5678", EMail = "test@example.com" };

            // ModelState を有効にする
            controller.ModelState.Clear();

            // Act リダイレクト
            // 追加・修正
            //var result = controller.Index(model) as RedirectToRouteResult;
            var result = controller.Index(model) as RedirectToActionResult;

            // Assert
            Assert.NotNull(result);

            // 追加・修正
            //Assert.Equal(model, result.Model);
            //Assert.Equal("second", result.RouteValues["action"]);
            Assert.Equal("second", result.ActionName);
            //Assert.Equal(model, result.RouteValues["model"]);
            Assert.Equal(model.Name, result.RouteValues["Name"]);
            Assert.Equal(model.Phone, result.RouteValues["Phone"]);
            Assert.Equal(model.EMail, result.RouteValues["EMail"]);
        }

        [Fact]
        public void Index_InvalidModel_ReturnsViewWithModel()
        {
            // Arrange
            var controller = new HomeController(_mockLogger.Object);
            // 空文字などでバリデーションエラーを想定
            var model = new InputViewModel { Name = "", Phone = "090-1234-5678", EMail = "test@example.com" };

            // ModelState にエラーを追加。ModelState.IsValid を false にするため
            // 単体テストでは自動バリデーションが走らないため
            controller.ModelState.AddModelError("Name", "Name is required");

            // Act
            var result = controller.Index(model) as ViewResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(model, result.Model);
        }






        [Fact]
        public void Second_Post_ValidModel_SetsViewBagMessage()
        {
            // Arrange
            var controller = new HomeController(_mockLogger.Object);
            var model = new InputViewModel { Name = "山田", Phone = "090-1234-5678", EMail = "test@example.com" };

            // Act
            var result = controller.Second(model) as ViewResult;

            // Assert
            Assert.NotNull(result);

            // 手で追加・修正
            //Assert.Equal("name:山田 tel:090-1234-5678 mail:test@example.com", controller.ViewBag.message);
            //Assert.Equal(new InputViewModel { name = "山田", tel = "090-1234-5678", mail = "test@example.com" }, result.Model);
            //var actualModel = Assert.IsType<InputViewModel>(result.Model);
            //Assert.Equal("山田", actualModel.Name);
            //Assert.Equal("090-1234-5678", actualModel.Phone);
            //Assert.Equal("test@example.com", actualModel.EMail);
            Assert.Equal(model, result.Model);
        }
    }


    public class IndexViewTests
    {
        [Fact]
        public void IndexView_ContainsNameTelMailInputs_AndSubmitButton()
        {
            // Arrange
            //var viewPath = "Views/Home/Index.cshtml";
            var projectRoot = GetProjectRoot();
            var viewPath = Path.Combine(projectRoot, "UnitTest2_mvc", "Views", "Home", "Index.cshtml");    
            var viewContent = File.ReadAllText(viewPath);

            // Act & Assert
            Assert.Matches(@"Html\.TextBoxFor\(.*Name.*\)", viewContent);
            Assert.Matches(@"Html\.TextBoxFor\(.*Phone.*\)", viewContent);
            Assert.Matches(@"Html\.TextBoxFor\(.*EMail.*\)", viewContent);
            Assert.Contains("type=\"submit\"", viewContent);
        }

        private string GetProjectRoot()
        {
            var dir = AppContext.BaseDirectory;
            while (!string.IsNullOrEmpty(dir) && !Directory.GetFiles(dir, "*.sln").Any())
            {
                dir = Directory.GetParent(dir)?.FullName;
            }
            return dir ?? throw new DirectoryNotFoundException("Solution root not found.");
        }

    }

}