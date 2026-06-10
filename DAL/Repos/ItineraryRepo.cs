using DAL.Interfaces;
using DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ItineraryRepo : IRepo<Itinerary, int, bool>
    {
        TravelContext db = new TravelContext();

        public List<Itinerary> Get()
        {
            return db.Itineraries.ToList();
        }

        public Itinerary Get(int id)
        {
            return db.Itineraries.Find(id);
        }

        public bool Create(Itinerary obj)
        {
            db.Itineraries.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(Itinerary obj)
        {
            var existing = db.Itineraries.Find(obj.Id);
            if (existing != null)
            {
                db.Entry(existing).CurrentValues.SetValues(obj);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool Delete(int id)
        {
            var i = Get(id);
            db.Itineraries.Remove(i);
            return db.SaveChanges() > 0;
        }
    }
}
