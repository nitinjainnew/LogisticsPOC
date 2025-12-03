using System.ComponentModel.DataAnnotations;

namespace LogisticsPOC.Models
{
    public class Route
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string RouteName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RouteStatus { get; set; } = "Planned"; // Planned, In Progress, Completed

        [Required]
        public DateTime DepartureDateTime { get; set; }

        public DateTime? EstimatedArrivalDateTime { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Foreign Key
        public int? TruckId { get; set; }

        // Navigation properties
        public Truck? Truck { get; set; }
        public ICollection<RouteLoad> RouteLoads { get; set; } = new List<RouteLoad>();
    }
}
