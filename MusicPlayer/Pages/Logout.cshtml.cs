using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace MusicWebsite.Pages
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnPostAsync()
        {
            // Xóa cookie đăng nhập
            await HttpContext.SignOutAsync();

            // Chuyển hướng về trang đăng nhập
            return RedirectToPage("/Login");
        }
    }
}
