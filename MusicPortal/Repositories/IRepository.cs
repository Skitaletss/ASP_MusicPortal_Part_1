using MusicPortal.Models;

namespace MusicPortal.Repositories
{
    public interface IRepository
    {
        Task<List<Song>> GetAllSongsAsync();
        Task<List<Song>> GetSongsByGenreAsync(int genreId);
        Task<Song?> GetSongByIdAsync(int id);
        Task AddSongAsync(Song song);
        Task DeleteSongAsync(int id);

        Task<(List<Song> Songs, int TotalCount)> GetFilteredSongsAsync(SongFilterModel filter);
        Task<List<Genre>> GetAllGenresAsync();

        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task AddGenreAsync(Genre genre);
        Task DeleteGenreAsync(int id);
    }
}