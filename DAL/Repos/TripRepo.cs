using DAL.Interfaces;
using DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class TripRepo : IRepo<Trip, int, bool>
    {
        TravelContext db = new TravelContext();

        public List<Trip> Get()
        {
            return db.Trips.ToList();
        }

        public Trip Get(int id)
        {
            return db.Trips.Find(id);
        }

        public bool Create(Trip obj)
        {
            db.Trips.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(Trip obj)
        {
            var existing = db.Trips.Find(obj.Id);
            if (existing != null)
            {
                db.Entry(existing).CurrentValues.SetValues(obj);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public bool Delete(int id)
        {
            var t = Get(id);
            db.Trips.Remove(t);
            return db.SaveChanges() > 0;
        }
    }
}
