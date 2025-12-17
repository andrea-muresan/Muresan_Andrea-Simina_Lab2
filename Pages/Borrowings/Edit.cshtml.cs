using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Muresan_Andrea_Simina_Lab2.Data;
using Muresan_Andrea_Simina_Lab2.Models;

namespace Muresan_Andrea_Simina_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Muresan_Andrea_Simina_Lab2Context _context;

        public EditModel(Muresan_Andrea_Simina_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public SelectList MembersSelectList { get; set; } = default!;
        public SelectList BooksSelectList { get; set; } = default!;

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

            
            ViewData["MemberID"] = new SelectList(
                await _context.Member.ToListAsync(),
                "ID",
                "FullName",  
                Borrowing.MemberID);

            ViewData["BookID"] = new SelectList(
                await _context.Book
                    .Include(bk => bk.Author)
                    .ToListAsync(),
                "ID",
                "TitleWithAuthor",
                Borrowing.BookID);

            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Borrowing.Any(e => e.ID == Borrowing.ID))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
