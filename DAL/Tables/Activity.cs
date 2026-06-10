using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Tables
{
    public class Activity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public string ActivityName { get; set; }
        public string Category { get; set; }
        public string Time { get; set; }
        public double Cost { get; set; }
        public string BookingInfo { get; set; }

        [ForeignKey("Itinerary")]
        public int ItineraryId { get; set; }
        public virtual Itinerary Itinerary { get; set; }
    }
}
