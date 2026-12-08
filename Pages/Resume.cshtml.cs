using Microsoft.AspNetCore.Mvc.RazorPages;
using MySite.Models;
namespace MySite.Pages
{
public class ResumeModel : PageModel
{
public Person Me { get; set; } = new Person();
public void OnGet()
{
Me = SiteData.Me;
}
}
}