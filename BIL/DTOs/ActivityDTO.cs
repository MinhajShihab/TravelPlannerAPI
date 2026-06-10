using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIL.DTOs
{
    public class ActivityDTO
    {
        public int Id { get; set; }
        public string ActivityName { get; set; }
        public double Cost { get; set; }
        public int ItineraryId { get; set; }
    }
}
