using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Tables
{
    public class Trip
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }

        public double TotalCost { get; set; }
        public DateTime EndDate { get; set; }
        public string Description { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        public virtual ICollection<Itinerary> Itineraries { get; set; }
        public virtual ICollection<Activity> Activities { get; set; }

        public Trip()
        {
            Itineraries = new List<Itinerary>();
            Activities = new List<Activity>();
        }
    }
}
