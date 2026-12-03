using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_vashamirskaya.Data;
using wt_lab12_12auth_validation_vashamirskaya.Models;

namespace wt_lab12_12auth_validation_vashamirskaya.Pages.BankAccounts;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<BankAccount> Accounts { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Accounts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(a => a.OwnerName.ToLower().Contains(Search.ToLower()));
        }

        Accounts = await query
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var account = await _context.Accounts.FindAsync(id);
        if (account != null)
        {
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}