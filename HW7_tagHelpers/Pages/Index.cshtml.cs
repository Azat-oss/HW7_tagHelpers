using HW7_tagHelpers.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HW7_tagHelpers.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public Transport Transport { get; set; } = new();
       
        public List<SelectListItem> Brands { get; set; } = new();

        private static readonly List<Brand> _brands = new()
        {
            new(1, "Лада"),
            new(2, "Honda"),
            new(3, "BMW"),
            new(4, "Giant"),
            new(5, "Yamaha")
        };

        public Dictionary<int, string> TransportTypes = new()
        {
            { 1, "Автомобиль" },
            { 2, "Мотоцикл" },
            { 3, "Велосипед" }
        };
        public void OnGet()
        {
            Brands = _brands.Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Name
            }).ToList();

            Transport = new Transport
            {
                IsAvailable = true,
                TypeId = 1,
                EngineCapacity = 5000,
                Price = 3_000_000
            };
        }

        public IActionResult OnPost()
        {
            Brands = _brands.Select(b => new SelectListItem
            {
                Value = b.Id.ToString(),
                Text = b.Name
            }).ToList();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string typeName = TransportTypes.TryGetValue(Transport.TypeId, out var name) ? name : "Неизвестно";
            string brandName = _brands.FirstOrDefault(b => b.Id == Transport.BrandId)?.Name ?? "—";

            TempData["SuccessMessage"] = $"Добавлен {typeName}: {Transport.Name} ({brandName}) за {Transport.Price:N0} руб.";
            return RedirectToPage();

        }

        public record Brand(int Id, string Name);

    }
}
