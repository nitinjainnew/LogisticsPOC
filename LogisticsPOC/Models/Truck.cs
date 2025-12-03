using System.ComponentModel.DataAnnotations;

namespace LogisticsPOC.Models
{
    public class Truck
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TruckNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TruckStatus { get; set; } = "Available"; // Available, Occupied

        [StringLength(100)]
        public string? DriverName { get; set; }

        [Range(0, double.MaxValue)]
        public double Capacity { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public ICollection<Route> Routes { get; set; } = new List<Route>();
    }
}
