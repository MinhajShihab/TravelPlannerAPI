using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Interfaces;
using DAL.Repos;
using DAL.Tables;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<User, int, bool> UserData()
        {
            return new UserRepo();
        }

        public static IAuth AuthData()
        {
            return new UserRepo();
        }

        public static IRepo<Token, string, Token> TokenData()
        {
            return new TokenRepo();
        }

        public static IRepo<Trip, int, bool> TripData()
        {
            return new TripRepo();
        }

        public static IRepo<Itinerary, int, bool> ItineraryData()
        {
            return new ItineraryRepo();
        }

        public static IRepo<Activity, int, bool> ActivityData()
        {
            return new ActivityRepo();
        }
    }
}
