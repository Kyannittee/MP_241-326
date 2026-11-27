using LibPasswordGenerator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebPasswordCreator.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public CharsetConfig CharsetConfig { get; set; } = new();

        [BindProperty]
        [Range(PasswordGenerator.MinLength, PasswordGenerator.MaxLength,
            ErrorMessage = "Длина должна быть от {1} до {2}.")]
        public int Length { get; set; } = PasswordGenerator.DefaultLength;

        [BindProperty]
        [Range(PasswordGenerator.MinCount, PasswordGenerator.MaxCount,
            ErrorMessage = "Количество паролей должна быть от {1} до {2}.")]
        public int Count { get; set; } = PasswordGenerator.DefaultCount;

        public string[] Passwords { get; set; } = [];

        public void OnPost()
        {
            if (!ModelState.IsValid) return; //вызовы

            try
            {
                Passwords = PasswordGenerator.GeneratorMany(Count, Length, CharsetConfig);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
    }
}
