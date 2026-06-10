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
    public class UserService
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<User, UserDTO>();
            cfg.CreateMap<UserDTO, User>();
        });

        static IMapper mapper = new Mapper(config);

        public static List<UserDTO> Get()
        {
            var data = DataAccessFactory.UserData().Get();
            return mapper.Map<List<UserDTO>>(data);
        }

        public static UserDTO Get(int id)
        {
            var data = DataAccessFactory.UserData().Get(id);
            return mapper.Map<UserDTO>(data);
        }

        public static bool Create  (string uname,string pass, string role= "User")
        {
           var newUser = new User
            {
                Uname = uname,
                Pass = pass,
                Role = role

            };
              return DataAccessFactory.UserData().Create(newUser);
        }
    }
}
