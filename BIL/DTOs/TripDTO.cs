using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIL.DTOs
{
    public class TripDTO
    {
        public int Id { get; set; }
        public string Destination { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public double TotalCost { get; set; }

        public int UserId { get; set; }
    }
}
