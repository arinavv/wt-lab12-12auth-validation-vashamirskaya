using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_vashamirskaya.Data;
using wt_lab12_12auth_validation_vashamirskaya.Models;

namespace wt_lab12_12auth_validation_vashamirskaya.Pages.BankAccounts;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public BankAccount? Account { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        Account = await _context.Accounts.FindAsync(id);

        if (Account == null)
        {
            return NotFound();
        }

        return Page();
    }
}