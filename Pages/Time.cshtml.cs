using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace lab_3_RJLOZANSKI.Pages // Change namespace to match your project
{
    public class TimeModel : PageModel
    {
        private readonly ILogger<TimeModel> _logger;

        public TimeModel(ILogger<TimeModel> logger)
        {
            _logger = logger;
        }
        public string Message { get; set; } = string.Empty;

        public List<int> LuckyNumbers { get; set; } = new List<int>();

        public void OnGet()
        {
            Message = "Your Lucky Numbers are:";
            LuckyNumbers= new List<int> { 1, 4, 11, 13, 21 };
            _logger.LogCritical("Time page accessed");
        }

    }
}