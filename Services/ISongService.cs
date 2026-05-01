
using Task5.Models;

namespace Task5.Services
{
    public interface ISongService
    {

        List<Song> GenerateSongs(long seed, int page, int pageSize, string region, double avgLikes);

    }
}