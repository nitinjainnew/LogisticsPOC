using System.ComponentModel.DataAnnotations;

namespace LogisticsPOC.Models
{
    public class Load
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string PickupLocation { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be greater than 0")]
        public double Weight { get; set; }

        [Required]
        [StringLength(50)]
        public string LoadStatus { get; set; } = "Pending"; // Pending, Assigned

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<RouteLoad> RouteLoads { get; set; } = new List<RouteLoad>();
    }
}
