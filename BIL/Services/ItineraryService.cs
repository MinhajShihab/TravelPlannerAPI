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
    public class ItineraryService
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Itinerary, ItineraryDTO>();
            cfg.CreateMap<ItineraryDTO, Itinerary>();
        });

        static IMapper mapper = new Mapper(config);
        public static List<ItineraryDTO> Get()
        {
            var data = DataAccessFactory.ItineraryData().Get();
            return mapper.Map<List<ItineraryDTO>>(data);
        }
        public static ItineraryDTO Get(int id)
        {
            var data = DataAccessFactory.ItineraryData().Get(id);
            return mapper.Map<ItineraryDTO>(data);
        }

        
        public static List<ItineraryDTO> GetByTrip(int tripId)
        {
            var data = DataAccessFactory.ItineraryData().Get().Where(i => i.TripId == tripId).ToList();

            return mapper.Map<List<ItineraryDTO>>(data);


        }

        public static bool Create(ItineraryDTO dto)
        {
            var entity = mapper.Map<Itinerary>(dto);
            return DataAccessFactory.ItineraryData().Create(entity);
        }

        public static bool Update(ItineraryDTO dto)
        {
            var existing = DataAccessFactory.ItineraryData().Get(dto.Id);
            if (existing == null) return false;

            existing.DayPlan = dto.DayPlan;
            existing.TripId = dto.TripId;
            return DataAccessFactory.ItineraryData().Update(existing);
        }

        public static bool Delete(int id)
        {
            return DataAccessFactory.ItineraryData().Delete(id);
        }

        public static string GetDailySummary(int tripId)
        {
            var data = DataAccessFactory.ItineraryData().Get().Where(i => i.TripId == tripId).ToList();


                    return $"Trip {tripId} has {data.Count} day plans.";
        }
    }
}
