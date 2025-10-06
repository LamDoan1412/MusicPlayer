using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;

namespace MusicWebsite.Pages
{
    public class UpdateModel : PageModel
    {
        [BindProperty]
        public IFormFile? SongFile { get; set; }

        public string? Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (SongFile == null || SongFile.Length == 0)
            {
                Message = "Vui lòng chọn một file MP3 để tải lên.";
                return Page();
            }

            var fileName = Path.GetFileName(SongFile.FileName);
            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "audio", fileName);

            try
            {
                // Đảm bảo thư mục tồn tại
                var directory = Path.GetDirectoryName(savePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Sao chép file
                using (var fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                {
                    await SongFile.CopyToAsync(fileStream);
                }

                Message = $"Đã tải lên thành công: {fileName}";
            }
            catch (UnauthorizedAccessException ex)
            {
                Message = $"Lỗi quyền truy cập: {ex.Message}. Vui lòng cấp quyền ghi cho wwwroot/audio.";
            }
            catch (IOException ex)
            {
                Message = $"Lỗi I/O khi sao chép file: {ex.Message}";
            }
            catch (Exception ex)
            {
                Message = $"Lỗi không xác định: {ex.Message}";
            }

            return Page();
        }
    }
}