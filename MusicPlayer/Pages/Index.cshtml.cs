using Microsoft.AspNetCore.Mvc.RazorPages;
using MusicWebsite.Models;
using MusicWebsite.Services;
using System.Collections.Generic;
using System.Linq;

namespace MusicWebsite.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SongService _songService;
        public List<Song> FilteredSongs { get; set; }
        public string SearchTerm { get; set; }
        public string ErrorMessage { get; set; } = ""; 

        public IndexModel(SongService songService)
        {
            _songService = songService ?? throw new ArgumentNullException(nameof(songService));
        }

        public void OnGet(string searchTerm)
        {
            SearchTerm = searchTerm ?? string.Empty; // Đ?m b?o SearchTerm không null
            var songs = _songService.GetSongs();

            if (songs == null)
            {
                ErrorMessage = "Không the tai danh sách bài hát. Vui long kiem tra thu muc audio.";
                FilteredSongs = new List<Song>();
                return;
            }

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                FilteredSongs = songs;
            }
            else
            {
                FilteredSongs = songs
                    .Where(s => s.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                s.Artist.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (!FilteredSongs.Any())
                {
                    ErrorMessage = "Khong co bai hat nao nhu the.";
                }
            }
        }
    }
}