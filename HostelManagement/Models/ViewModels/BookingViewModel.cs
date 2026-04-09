using System.Collections.Generic;

namespace HostelManagementSystem.Models
{
    public class BookingViewModel
    {
        public Booking Booking { get; set; }
        public List<Student> Students { get; set; }
        public List<Room> Rooms { get; set; }
    }
}
