using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models
{
    public class Expence
    {
        public int Id { get; set; }
        [Required]
        public string Description { get; set; } = null!;
        [Required]

        public string Category { get; set; } = null!;
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "your amount i need to be more than 0")]
        public double Amount {  get; set; }
        

        public DateTime Date { get; set; } = DateTime.Now;





    }
}
