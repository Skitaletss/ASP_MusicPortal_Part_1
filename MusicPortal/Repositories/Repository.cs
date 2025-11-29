using Microsoft.EntityFrameworkCore;
using MusicPortal.Models;
using System.Linq.Expressions;

namespace MusicPortal.Repositories
{
    public class Repository : IRepository
    {
        private readonly MusicPortalContext _context;

        public Repository(MusicPortalContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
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

        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Song>> GetAllSongsAsync()
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .ToListAsync();
        }

        public async Task<List<Song>> GetSongsByGenreAsync(int genreId)
        {
            return await _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .Where(s => s.GenreId == genreId)
                .ToListAsync();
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
            return await _context.Genres.ToListAsync();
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

        public async Task<(List<Song> Songs, int TotalCount)> GetSongsAsync(SortFilterModel filter)
        {
            var query = _context.Songs
                .Include(s => s.Genre)
                .Include(s => s.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.TitleFilter))
            {
                query = query.Where(s => s.Title != null && s.Title.Contains(filter.TitleFilter));
            }

            if (!string.IsNullOrEmpty(filter.ArtistFilter))
            {
                query = query.Where(s => s.Artist != null && s.Artist.Contains(filter.ArtistFilter));
            }

            if (filter.GenreFilter.HasValue && filter.GenreFilter.Value > 0)
            {
                query = query.Where(s => s.GenreId == filter.GenreFilter.Value);
            }

            var totalCount = await query.CountAsync();

            var sortExpression = Song.GetSortExpression(filter.SortOrder);
            var isDescending = Song.IsSortDescending(filter.SortOrder);

            if (isDescending)
            {
                query = query.OrderByDescending(sortExpression);
            }
            else
            {
                query = query.OrderBy(sortExpression);
            }

            var songs = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (songs, totalCount);
        }
    }
}