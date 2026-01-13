using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace RazorStar.Pages
{
    public class ProcessPageModel : PageModel
    {
        public void OnGet()
        {
            Process[] processList = Process.GetProcesses();
            ViewData["Procs"] = processList;
        }
    }
}
