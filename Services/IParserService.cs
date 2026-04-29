using System.Threading.Tasks;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public interface IParserService
    {
        Task<PostInfo?> ParsePostAsync(string url);
        bool IsValidTwitterUrl(string url);
    }
}
