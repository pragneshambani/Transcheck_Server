using Microsoft.EntityFrameworkCore;
using TCheckAPI.DB;
using TCheckAPI.Interfaces;
using TCheckAPI.Models;


namespace TCheckAPI.Services
{
    public class RegularExpressionService : IRegularExpressionService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _emailService;

        public RegularExpressionService(ApplicationDbContext context, INotificationService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<List<RegularExpression>> GetAllRegularExpressionAsync()
        {
            
            //var records = await fileReaderService.ReadAllLinesAsync<RegularExpression>("regularexpressions.csv");
            //return records;
            return await _context.RegularExpressions.ToListAsync();

        }

        public async Task<RegularExpression> AddRegularExpressionAsync(RegularExpression regex1)
        {
            regex1.Id = Guid.NewGuid().ToString();
            _context.RegularExpressions.Add(regex1);
            await _context.SaveChangesAsync();
            return regex1;
        }

        public async Task<RegularExpression?> GetByIdAsync(string id)
        {
            return await _context.RegularExpressions.FindAsync(id);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var regex1 = await _context.RegularExpressions.FindAsync(id);
            if (regex1 == null) return false;

            _context.RegularExpressions.Remove(regex1);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(RegularExpression existing)
        {
            _context.RegularExpressions.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<bool> RequestRegularExpressionAsync(string template, string senderEmail)
        {
            _emailService.SendAsync(string.Empty, "Request for new Regular Expression", $"Please create a new regular expression for the following template: {template}");
            return _emailService.SendAsync(senderEmail, "TCheck: Request for new Message", $"Thank you for sharing message format, we shall notify you when we are done updating following template: {template}");
        }
    }
}
