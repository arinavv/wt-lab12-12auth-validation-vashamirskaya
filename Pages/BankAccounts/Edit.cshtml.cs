using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_vashamirskaya.Data;
using wt_lab12_12auth_validation_vashamirskaya.Models;

namespace wt_lab12_12auth_validation_vashamirskaya.Pages.BankAccounts;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public BankAccount Account { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var accountFromDb = await _context.Accounts.FindAsync(id);
        if (accountFromDb == null)
        {
            return NotFound();
        }

        Account = accountFromDb;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var accountToUpdate = await _context.Accounts.FindAsync(Account.Id);
        if (accountToUpdate == null)
        {
            return NotFound();
        }

        accountToUpdate.OwnerName = Account.OwnerName;
        accountToUpdate.Balance = Account.Balance;
        accountToUpdate.AccountType = Account.AccountType;

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}