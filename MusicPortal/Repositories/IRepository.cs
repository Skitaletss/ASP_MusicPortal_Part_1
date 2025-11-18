using MusicPortal.Models;

namespace MusicPortal.Repositories
{
    public interface IRepository
    {
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByEmailAsync(string email);
        Task<List<User>> GetAllUsersAsync();
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);

        Task<Song?> GetSongByIdAsync(int id);
        Task<List<Song>> GetAllSongsAsync();
        Task<List<Song>> GetSongsByGenreAsync(int genreId);
        Task AddSongAsync(Song song);
        Task UpdateSongAsync(Song song);
        Task DeleteSongAsync(int id);

        Task<Genre?> GetGenreByIdAsync(int id);
        Task<List<Genre>> GetAllGenresAsync();
        Task AddGenreAsync(Genre genre);
        Task UpdateGenreAsync(Genre genre);
        Task DeleteGenreAsync(int id);

        Task SaveChangesAsync();
    }
}