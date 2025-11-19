using System.ComponentModel.DataAnnotations;

namespace UnitTest2_mvc.Models
{
    public class InputViewModel
    {
        [Required(ErrorMessage = "名前は必須です。")]
        public string Name { get; set; }

        [Phone(ErrorMessage = "正しい電話番号を入力してください。")]
        public string ?Phone { get; set; }

        [EmailAddress(ErrorMessage = "有効なメールアドレスを入力してください。")]
        public string ?EMail { get; set; }
    }
}
