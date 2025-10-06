let currentSongIndex = -1; // Mặc định chưa chọn bài
let isShuffle = false;
let isRepeat = false;

const audio = document.getElementById("audioPlayer");
const shuffleBtn = document.getElementById("shuffleBtn");
const playBtn = document.getElementById("playBtn");
const repeatBtn = document.getElementById("repeatBtn");
const songTitle = document.getElementById("songTitle");
const songArtist = document.getElementById("songArtist");
const currentTime = document.getElementById("currentTime");
const duration = document.getElementById("duration");
const progress = document.getElementById("progress");
const progressBar = document.getElementById("progressBar");
const albumImage = document.getElementById("albumImage");

// 🎵 PHÁT BÀI HÁT
function playSong(url, title, artist, index) {
    if (!audio) return console.error("Không tìm thấy audio player!");
    currentSongIndex = index;
    audio.src = url;
    audio.play().catch(error => {
        console.error("Lỗi khi phát nhạc:", error);
        songTitle.innerText = "Lỗi khi phát: " + title;
    });
    songTitle.innerText = title;
    songArtist.innerText = artist;
    playBtn.innerHTML = '<i class="bi bi-pause-fill play-btn"></i>';
    document.title = "▶️ " + title;

    // Ảnh quay khi phát
    if (albumImage) albumImage.style.animationPlayState = "running";
}

// ⏯️ PHÁT / TẠM DỪNG
function togglePlay() {
    if (!audio) return console.error("Không tìm thấy audio player!");

    if (audio.paused) {
        if (currentSongIndex === -1 && songs.length > 0) {
            // Nếu chưa chọn bài nào, phát bài đầu tiên
            playSong(songs[0].Url, songs[0].Title, songs[0].Artist, 0);
        } else {
            audio.play().catch(error => console.error("Lỗi khi phát nhạc:", error));
        }
        playBtn.innerHTML = '<i class="bi bi-pause-fill play-btn"></i>';
        if (albumImage) albumImage.style.animationPlayState = "running";
    } else {
        audio.pause();
        playBtn.innerHTML = '<i class="bi bi-play-fill play-btn"></i>';
        if (albumImage) albumImage.style.animationPlayState = "paused";
    }
}

// 🔀 NGẪU NHIÊN
function toggleShuffle() {
    isShuffle = !isShuffle;
    shuffleBtn.classList.toggle("active-shuffle", isShuffle);
}

// 🔁 LẶP LẠI
function toggleRepeat() {
    isRepeat = !isRepeat;
    repeatBtn.classList.toggle("active-shuffle", isRepeat);
}

// ⏭️ BÀI TIẾP
function nextSong() {
    if (songs.length === 0) return;
    currentSongIndex = isShuffle
        ? Math.floor(Math.random() * songs.length)
        : (currentSongIndex + 1) % songs.length;
    const song = songs[currentSongIndex];
    playSong(song.Url, song.Title, song.Artist, currentSongIndex);
}

// ⏮️ BÀI TRƯỚC
function previousSong() {
    if (songs.length === 0) return;
    currentSongIndex = isShuffle
        ? Math.floor(Math.random() * songs.length)
        : (currentSongIndex - 1 + songs.length) % songs.length;
    const song = songs[currentSongIndex];
    playSong(song.Url, song.Title, song.Artist, currentSongIndex);
}

// 🔚 KHI HẾT BÀI
function onSongEnded() {
    if (isRepeat) {
        audio.currentTime = 0;
        audio.play().catch(error => console.error("Lỗi khi phát nhạc:", error));
    } else {
        nextSong();
    }
}

// ⏪ / ⏩ tua nhanh
function rewind() {
    audio.currentTime = Math.max(0, audio.currentTime - 10);
}
function fastForward() {
    audio.currentTime = Math.min(audio.duration, audio.currentTime + 10);
}

// 🎚️ Thanh tiến trình
function seek(event) {
    const rect = progressBar.getBoundingClientRect();
    const pos = (event.clientX - rect.left) / rect.width;
    audio.currentTime = pos * audio.duration;
}

// ⏱️ Hiển thị thời gian
function formatTime(seconds) {
    const minutes = Math.floor(seconds / 60);
    const secs = Math.floor(seconds % 60);
    return `${minutes}:${secs < 10 ? "0" : ""}${secs}`;
}

audio.addEventListener("timeupdate", () => {
    const progressPercent = (audio.currentTime / audio.duration) * 100 || 0;
    progress.style.width = progressPercent + "%";
    currentTime.innerText = formatTime(audio.currentTime);
    duration.innerText = isNaN(audio.duration) ? "0:00" : formatTime(audio.duration);
});

// 📋 ẨN/HIỆN danh sách
function togglePlaylist() {
    const playlist = document.getElementById("playlist");
    const toggleBtn = document.querySelector(".toggle-playlist-btn");
    if (playlist.style.display === "none") {
        playlist.style.display = "block";
        toggleBtn.innerHTML = '<i class="bi bi-list-ul me-2"></i>Ẩn danh sách nhạc';
    } else {
        playlist.style.display = "none";
        toggleBtn.innerHTML = '<i class="bi bi-list-ul me-2"></i>Hiện danh sách nhạc';
    }
}

// 🚫 KHÔNG TỰ PHÁT KHI VÀO TRANG
window.onload = function () {
    if (typeof songs !== 'undefined' && songs.length > 0) {
        songTitle.innerText = "Chưa chọn bài hát";
        songArtist.innerText = "Unknown";
        if (albumImage) albumImage.style.animationPlayState = "paused";
    }
};

// 🔊 Điều chỉnh âm lượng
const volumeSlider = document.getElementById("volumeSlider");
if (volumeSlider && audio) {
    volumeSlider.addEventListener("input", function () {
        audio.volume = parseFloat(this.value);
    });
}

// 🌀 ẢNH QUAY THEO NHẠC
audio.addEventListener("play", () => {
    if (albumImage) albumImage.style.animationPlayState = "running";
});
audio.addEventListener("pause", () => {
    if (albumImage) albumImage.style.animationPlayState = "paused";
});
audio.addEventListener("ended", () => {
    if (albumImage) albumImage.style.animationPlayState = "paused";
});
