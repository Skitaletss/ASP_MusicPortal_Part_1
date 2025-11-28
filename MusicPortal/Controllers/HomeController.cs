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
            var filter = new SongFilterModel
            {
                Page = 1,
                PageSize = 6,
                SortOrder = "date_desc"
            };
            var (songs, totalCount) = await _repository.GetFilteredSongsAsync(filter);

            var genres = await _repository.GetAllGenresAsync();
            ViewBag.Genres = genres;
            return View(songs);
        }

        public async Task<IActionResult> Songs(SongFilterModel filter)
        {
            filter.Page = filter.Page == 0 ? 1 : filter.Page;
            filter.PageSize = 9;

            var (songs, totalCount) = await _repository.GetFilteredSongsAsync(filter);
            var genres = await _repository.GetAllGenresAsync();

            ViewBag.Genres = genres;
            ViewBag.Filter = filter;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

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