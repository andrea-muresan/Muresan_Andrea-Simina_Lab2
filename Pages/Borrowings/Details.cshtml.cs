using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Andrea_Simina_Lab2.Data;
using Muresan_Andrea_Simina_Lab2.Models;

namespace Muresan_Andrea_Simina_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Muresan_Andrea_Simina_Lab2Context _context;

        public DetailsModel(Muresan_Andrea_Simina_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book)
                    .ThenInclude(bk => bk.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null)
                return NotFound();

            return Page();
        }
    }
}
