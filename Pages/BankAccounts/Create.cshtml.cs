using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_vashamirskaya.Data;
using wt_lab12_12auth_validation_vashamirskaya.Models;

namespace wt_lab12_12auth_validation_vashamirskaya.Pages.BankAccounts;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public BankAccount Account { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Accounts.Add(Account);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}