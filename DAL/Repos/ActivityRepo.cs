using DAL.Interfaces;
using DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class ActivityRepo : IRepo<Activity, int, bool>
    {
        TravelContext db = new TravelContext();

        public List<Activity> Get()
        {
            return db.Activities.ToList();
        }

        public Activity Get(int id)
        {
            return db.Activities.Find(id);
        }

        public bool Create(Activity obj)
        {
            db.Activities.Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(Activity obj)
        {
            var existing = db.Activities.Find(obj.Id);
            if (existing != null)
            {
                db.Entry(existing).CurrentValues.SetValues(obj);
                return db.SaveChanges() > 0;
            }
            return false;
        }

         public bool Delete(int id)
        {
            var a = Get(id);
            db.Activities.Remove(a);
            return db.SaveChanges() > 0;
        }
    }
}
