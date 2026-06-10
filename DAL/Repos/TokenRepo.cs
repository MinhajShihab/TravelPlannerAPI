using DAL.Interfaces;
using DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    internal class TokenRepo : IRepo<Token, string, Token>
    {
        TravelContext db = new TravelContext();

        public List<Token> Get()
        {
            return db.Tokens.ToList();
        }

        public Token Get(string key)
        {
            return db.Tokens.FirstOrDefault(t => t.Key == key);
        }

        public Token Create(Token obj)
        {
            db.Tokens.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Token Update(Token obj)
        {
            var existing = db.Tokens.FirstOrDefault(t => t.Key == obj.Key);
            if (existing != null)
            {
                db.Entry(existing).CurrentValues.SetValues(obj);
                db.SaveChanges();
                return obj;
            }
            return null;
        }

        public Token Delete(string key)
        {
            var t = Get(key);
            if (t != null)
            {
                db.Tokens.Remove(t);
                db.SaveChanges();
                return t;
            }
            return null;
        }
    }
}
