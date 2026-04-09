using System.ComponentModel.DataAnnotations;

namespace HostelManagementSystem.Models
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        [Required, Display(Name = "Room Number")]
        public string RoomNumber { get; set; }

        [Required, Display(Name = "Room Type")]
        public string RoomType { get; set; } // e.g., Single, Double, Triple

        [Required, Range(1, 10)]
        public int MaxCapacity { get; set; }

        public int CurrentOccupancy { get; set; } = 0;

        [Required, DataType(DataType.Currency)]
        public decimal MonthlyRent { get; set; }

        public string Status { get; set; } = "Available"; // Available, Full, Maintenance
    }
}