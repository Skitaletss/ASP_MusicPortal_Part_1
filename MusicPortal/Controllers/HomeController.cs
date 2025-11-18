using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MusicPortal.Models;
using MusicPortal.Repositories;

namespace MusicPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository _repository;
        private readonly IStringLocalizer<HomeController> _localizer;

        public HomeController(IRepository repository, IStringLocalizer<HomeController> localizer)
        {
            _repository = repository;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.WelcomeMessage = _localizer["Welcome"];

            var songs = await _repository.GetAllSongsAsync();
            var genres = await _repository.GetAllGenresAsync();
            ViewBag.Genres = genres;
            return View(songs);
        }

        public async Task<IActionResult> Songs(int? genreId)
        {
            List<Song> songs;
            if (genreId.HasValue)
            {
                songs = await _repository.GetSongsByGenreAsync(genreId.Value);
            }
            else
            {
                songs = await _repository.GetAllSongsAsync();
            }

            var genres = await _repository.GetAllGenresAsync();
            ViewBag.Genres = genres;
            ViewBag.SelectedGenre = genreId;

            return View(songs);
        }

        public async Task<IActionResult> Download(int id)
        {
            var song = await _repository.GetSongByIdAsync(id);
            if (song == null)
            {
                return NotFound();
            }

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var path = Path.Combine(uploadsPath, song.FileName ?? "song.mp3");
            if (!System.IO.File.Exists(path))
            {
                return NotFound();
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "audio/mpeg", $"{song.Artist} - {song.Title}.mp3");
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl);
        }
    }
}