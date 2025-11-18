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

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await GetUserByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await SaveChangesAsync();
            }
        }

        public async Task<Song?> GetSongByIdAsync(int id)
        {
            return await _context.Songs
                .Include(s => s.Genre!)
                .Include(s => s.User!)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<Song>> GetAllSongsAsync()
        {
            return await _context.Songs
                .Include(s => s.Genre!)
                .Include(s => s.User!)
                .ToListAsync();
        }

        public async Task<List<Song>> GetSongsByGenreAsync(int genreId)
        {
            return await _context.Songs
                .Include(s => s.Genre!)
                .Include(s => s.User!)
                .Where(s => s.GenreId == genreId)
                .ToListAsync();
        }

        public async Task AddSongAsync(Song song)
        {
            await _context.Songs.AddAsync(song);
            await SaveChangesAsync();
        }

        public async Task UpdateSongAsync(Song song)
        {
            _context.Songs.Update(song);
            await SaveChangesAsync();
        }

        public async Task DeleteSongAsync(int id)
        {
            var song = await GetSongByIdAsync(id);
            if (song != null)
            {
                _context.Songs.Remove(song);
                await SaveChangesAsync();
            }
        }

        public async Task<Genre?> GetGenreByIdAsync(int id)
        {
            return await _context.Genres.FindAsync(id);
        }

        public async Task<List<Genre>> GetAllGenresAsync()
        {
            return await _context.Genres.ToListAsync();
        }

        public async Task AddGenreAsync(Genre genre)
        {
            await _context.Genres.AddAsync(genre);
            await SaveChangesAsync();
        }

        public async Task UpdateGenreAsync(Genre genre)
        {
            _context.Genres.Update(genre);
            await SaveChangesAsync();
        }

        public async Task DeleteGenreAsync(int id)
        {
            var genre = await GetGenreByIdAsync(id);
            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await SaveChangesAsync();
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}