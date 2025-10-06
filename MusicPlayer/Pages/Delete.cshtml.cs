using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicWebsite.Models;

namespace MusicWebsite.Pages
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public string SongId { get; set; }
        public string ErrorMessage { get; set; }
        public List<SelectListItem> Songs { get; set; }

        public void OnGet()
        {
            Songs = GetSongs().Select(s => new SelectListItem
            {
                Value = s.Url,
                Text = $"{s.Title} - {s.Artist}"
            }).ToList();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(SongId))
            {
                ErrorMessage = "Vui lòng chọn một bài hát để xóa.";
                return Page();
            }

            var audioPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "audio");
            var fileName = Path.GetFileName(SongId); // Lấy tên file từ Url
            var filePath = Path.Combine(audioPath, fileName);

            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    return RedirectToPage("/Index");
                }
                else
                {
                    ErrorMessage = "Bài hát không tồn tại.";
                    return Page();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                ErrorMessage = $"Lỗi quyền truy cập: {ex.Message}";
                return Page();
            }
            catch (IOException ex)
            {
                ErrorMessage = $"Lỗi I/O: {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi không xác định: {ex.Message}";
                return Page();
            }
        }

        private List<Song> GetSongs()
        {
            var songs = new List<Song>();
            var audioPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "audio");
            if (Directory.Exists(audioPath))
            {
                foreach (var file in Directory.GetFiles(audioPath, "*.mp3"))
                {
                    songs.Add(new Song
                    {
                        Url = "/audio/" + Path.GetFileName(file),
                        Title = Path.GetFileNameWithoutExtension(file),
                        Artist = "Unknown"
                    });
                }
            }
            return songs;
        }
    }
}