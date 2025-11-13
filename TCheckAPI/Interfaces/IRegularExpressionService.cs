using TCheckAPI.Models;

namespace TCheckAPI.Interfaces
{
    public interface IRegularExpressionService
    {
        Task<List<RegularExpression>> GetAllRegularExpressionAsync();
        Task<RegularExpression> AddRegularExpressionAsync(RegularExpression regex1);
        Task<RegularExpression?> GetByIdAsync(string id);
        Task<bool> DeleteAsync(string id);
        Task<bool> UpdateAsync(RegularExpression existing);
        Task<bool> RequestRegularExpressionAsync(string template, string senderEmail);
    }
}
