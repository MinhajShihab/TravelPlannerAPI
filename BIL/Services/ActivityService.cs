using AutoMapper;
using BIL.DTOs;
using DAL;
using DAL.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIL.Services
{
    public class ActivityService
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Activity, ActivityDTO>();
            cfg.CreateMap<ActivityDTO, Activity>();
        });

        static IMapper mapper = new Mapper(config);
        public static List<ActivityDTO> Get()
        {
            var data = DataAccessFactory.ActivityData().Get();
            return mapper.Map<List<ActivityDTO>>(data);
        }
        public static ActivityDTO Get(int id)
        {
            var data = DataAccessFactory.ActivityData().Get(id);
            return mapper.Map<ActivityDTO>(data);
        }

        public static bool Create(ActivityDTO dto)
        {
            var data = mapper.Map<Activity>(dto);
            var ok = DataAccessFactory.ActivityData().Create(data);

            var itinerary = DataAccessFactory.ItineraryData().Get(dto.ItineraryId);
            if (itinerary != null)
                TripService.RecalculateTotalCost(itinerary.TripId);
            return ok;
        }


        public static bool Update(ActivityDTO dto)
        {
            var existing = DataAccessFactory.ActivityData().Get(dto.Id);
            if (existing == null) return false;

            existing.ActivityName = dto.ActivityName;
            existing.Cost = dto.Cost;
            existing.ItineraryId = dto.ItineraryId;

            var ok = DataAccessFactory.ActivityData().Update(existing);
            var itinerary = DataAccessFactory.ItineraryData().Get(existing.ItineraryId);
            if (itinerary != null)
               TripService.RecalculateTotalCost(itinerary.TripId);
           return ok;
        }

        public static bool Delete(int id)
        {
            var existing = DataAccessFactory.ActivityData().Get(id);
            if (existing == null) return false;

            var itinerary = DataAccessFactory.ItineraryData().Get(existing.ItineraryId);
            var ok = DataAccessFactory.ActivityData().Delete(id);
            if (itinerary != null)
                TripService.RecalculateTotalCost(itinerary.TripId);

            return ok;
        }

        public static double GetTotalCostByTrip(int tripId)
        {
            var itineraryIds = DataAccessFactory.ItineraryData().Get()
                              .Where(i => i.TripId == tripId)
                              .Select(i => i.Id)
                              .ToList();

            var activities = DataAccessFactory.ActivityData().Get()
                             .Where(a => itineraryIds.Contains(a.ItineraryId))
                             .ToList();

            return activities.Sum(a => a.Cost);
        }
    }
}
