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
    public class TripService
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Trip, TripDTO>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("yyyy-MM-dd")));

            cfg.CreateMap<TripDTO, Trip>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => DateTime.Parse(src.StartDate)))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => DateTime.Parse(src.EndDate)));
        });

        static IMapper mapper = new Mapper(config);

        public static List<TripDTO> Get()
        {
            var data = DataAccessFactory.TripData().Get();
            return mapper.Map<List<TripDTO>>(data);
        }

        public static TripDTO Get(int id)
        {
            var data = DataAccessFactory.TripData().Get(id);
            return mapper.Map<TripDTO>(data);
        }

        public static bool Create(TripDTO dto)
        {
            var data = mapper.Map<Trip>(dto);
            return DataAccessFactory.TripData().Create(data);
        }

        public static bool Update(TripDTO dto)
        {
            var existing = DataAccessFactory.TripData().Get(dto.Id);
            if (existing == null) return false;

            existing.Destination = dto.Destination;
            existing.StartDate = DateTime.Parse(dto.StartDate);
            existing.EndDate = DateTime.Parse(dto.EndDate);
            existing.TotalCost = dto.TotalCost;

            return DataAccessFactory.TripData().Update(existing);
        }
        public static bool Delete(int id)
        {
            return DataAccessFactory.TripData().Delete(id);
        }

       
        public static List<TripDTO> Search(string keyword)
        {
            var data = DataAccessFactory.TripData().Get()
                       .Where(t =>t.Destination.ToLower().Contains(keyword.ToLower()))
                        .ToList();
            return mapper.Map<List<TripDTO>>(data);
        }
        public static List<TripDTO> UpcomingTrips()
        {
            DateTime today = DateTime.Now.Date;
            DateTime nextWeek = today.AddDays(7);

            var data = DataAccessFactory.TripData().Get()
                        .Where(t => t.StartDate >= today && t.StartDate <= nextWeek)
                        .ToList();

            return mapper.Map<List<TripDTO>>(data);
        }
        public static bool RecalculateTotalCost(int tripId)
        {
            var total = ActivityService.GetTotalCostByTrip(tripId);
            var trip = DataAccessFactory.TripData().Get(tripId);
            if (trip == null)
                return false;
              trip.TotalCost = total;
            return DataAccessFactory.TripData().Update(trip);
        }
    }
}
