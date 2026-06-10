using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIL.DTOs
{
    public class ItineraryDTO
    {
        public int Id { get; set; }
        public string DayPlan { get; set; }
        public int TripId { get; set; }
    }
}
