using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Andrea_Simina_Lab2.Data;
using Muresan_Andrea_Simina_Lab2.Models;
using Muresan_Andrea_Simina_Lab2.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Muresan_Andrea_Simina_Lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Muresan_Andrea_Simina_Lab2.Data.Muresan_Andrea_Simina_Lab2Context _context;

        public IndexModel(Muresan_Andrea_Simina_Lab2.Data.Muresan_Andrea_Simina_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;

        public PublisherIndexData PublisherData { get; set; }
        public int PublisherID { get; set; }
        public int BookID { get; set; }
        public async Task OnGetAsync(int? id, int? bookID)
        {
            PublisherData = new PublisherIndexData();
            PublisherData.Publishers = await _context.Publisher
            .Include(i => i.Books)
            .ThenInclude(c => c.Author)
            .OrderBy(i => i.PublisherName)
            .ToListAsync();
            if (id != null)
            {
                PublisherID = id.Value;
                Publisher publisher = PublisherData.Publishers
                .Where(i => i.ID == id.Value).Single();
                PublisherData.Books = publisher.Books;
            }
        }
    }
}
