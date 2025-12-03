namespace LogisticsPOC.Models
{
    // Many-to-Many relationship between Route and Load
    public class RouteLoad
    {
        public int RouteId { get; set; }
        public Route Route { get; set; } = null!;
        public int LoadId { get; set; }
        public Load Load { get; set; } = null!;
        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }
}
