using Microsoft.EntityFrameworkCore;
using MusicPortal.Models;

namespace MusicPortal.Repositories
{
    public class Repository : IRepository
    {
        private readonly MusicPortalContext _context;

        public Repository(MusicPortalContext context)
        {
            _context = context;
        }

        public async Task<(List<Song> Songs, int TotalCount)> GetFilteredSongsAsync(SongFilterModel filter)
        {
            var query = _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .AsQueryable();

            if (filter.GenreId.HasValue && filter.GenreId.Value > 0)
            {
                query = query.Where(s => s.GenreId == filter.GenreId.Value);
            }

            if (!string.IsNullOrEmpty(filter.Artist))
            {
                query = query.Where(s => s.Artist!.Contains(filter.Artist));
            }

            if (!string.IsNullOrEmpty(filter.SearchString))
            {
                query = query.Where(s =>
                    s.Title!.Contains(filter.SearchString) ||
                    s.Artist!.Contains(filter.SearchString));
            }

            query = filter.SortOrder?.ToLower() switch
            {
                "title_asc" => query.OrderBy(s => s.Title),
                "title_desc" => query.OrderByDescending(s => s.Title),
                "artist_asc" => query.OrderBy(s => s.Artist),
                "artist_desc" => query.OrderByDescending(s => s.Artist),
                "date_asc" => query.OrderBy(s => s.UploadDate),
                "date_desc" => query.OrderByDescending(s => s.UploadDate),
                "genre_asc" => query.OrderBy(s => s.Genre!.Name),
                "genre_desc" => query.OrderByDescending(s => s.Genre!.Name),
                _ => query.OrderByDescending(s => s.UploadDate) 
            };

            var totalCount = await query.CountAsync();

            var songs = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (songs, totalCount);
        }

        public async Task<List<Song>> GetAllSongsAsync()
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .OrderByDescending(s => s.UploadDate)
                .ToListAsync();
        }

        public async Task<List<Song>> GetSongsByGenreAsync(int genreId)
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .Where(s => s.GenreId == genreId)
                .OrderByDescending(s => s.UploadDate)
                .ToListAsync();
        }

        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task AddSongAsync(Song song)
        {
            _context.Songs.Add(song);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSongAsync(int id)
        {
            var song = await _context.Songs.FindAsync(id);
            if (song != null)
            {
                _context.Songs.Remove(song);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres.OrderBy(g => g.Name).ToListAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.OrderBy(u => u.Username).ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddGenreAsync(Genre genre)
        {
            _context.Genres.Add(genre);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteGenreAsync(int id)
        {
            var genre = await _context.Genres.FindAsync(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
            }
        }
    }
}