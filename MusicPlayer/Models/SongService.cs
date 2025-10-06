using Microsoft.AspNetCore.Hosting;
using MusicWebsite.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MusicWebsite.Services
{
    public class SongService
    {
        private readonly string _audioPath;

        public SongService(IWebHostEnvironment env)
        {
            _audioPath = Path.Combine(env.WebRootPath, "audio");

            // Tạo thư mục nếu chưa có
            if (!Directory.Exists(_audioPath))
            {
                Directory.CreateDirectory(_audioPath);
            }
        }

        /// <summary>
        /// Lấy danh sách bài hát từ thư mục wwwroot/audio
        /// </summary>
        public List<Song> GetSongs()
        {
            var songs = new List<Song>();

            try
            {
                if (!Directory.Exists(_audioPath))
                    return songs;

                var files = Directory.GetFiles(_audioPath, "*.mp3", SearchOption.TopDirectoryOnly);

                foreach (var (file, index) in files.Select((f, i) => (f, i)))
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var artist = "Unknown";
                    var title = fileName;

                    // Nếu tên file dạng "Nghệ sĩ - Tên bài.mp3" thì tách ra
                    if (fileName.Contains(" - "))
                    {
                        var parts = fileName.Split(" - ", 2, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length == 2)
                        {
                            artist = parts[0].Trim();
                            title = parts[1].Trim();
                        }
                    }

                    songs.Add(new Song
                    {
                        Id = index + 1,
                        Title = title,
                        Artist = artist,
                        Url = $"/audio/{Path.GetFileName(file)}"
                    });
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"❌ Lỗi quyền truy cập thư mục audio: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"❌ Lỗi I/O khi đọc file nhạc: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi không xác định khi lấy danh sách bài hát: {ex.Message}");
            }

            return songs.OrderBy(s => s.Title).ToList(); // Sắp xếp A-Z
        }
    }
}
