namespace RazorStar.Pages
{
    public class BindProcessDetailPageModel : PageModel
    {
        [BindProperty]
        public Process? MyProc {get; set;}
        public void OnGet(int id)
        {
            MyProc = Process.GetProcessById(id);
        }
    }
}
