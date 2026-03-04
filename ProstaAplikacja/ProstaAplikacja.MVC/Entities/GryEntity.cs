using System.ComponentModel.DataAnnotations;

namespace ProstaAplikacja.MVC.Entities
{
    public class GryEntity
    {
        public int Id { get; set; }

        [Display(Name = "Game Name")]
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;

        [Display(Name = "Username")]
        public string Address { get; set; } = default!;

        [Display(Name = "Rating 1-10")]
        public string Grade { get; set; } = default!;
    }
}
