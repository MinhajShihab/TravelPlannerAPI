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
    public class AuthService
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Token, TokenDTO>()
               .ForMember(dest => dest.Uname, opt => opt.MapFrom(src => src.User.Uname))
               .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.User.Role));
        });

        static IMapper mapper = new Mapper(config);

        // 🔹 Authenticate user and generate token
        public static TokenDTO Authenticate(string uname, string pass)
        {
            var user = DataAccessFactory.AuthData().Authenticate(uname, pass);
            if (user == null) return null;

            var token = new Token
            {
                Key = Guid.NewGuid().ToString(),
                UId = user.Id,
                CreatedAt = DateTime.Now,
                ExpiredAt = DateTime.Now.AddHours(1)
            };

            DataAccessFactory.TokenData().Create(token);
            token.User = user; // include user data for mapping
            return mapper.Map<TokenDTO>(token);
        }

        // 🔹 Check token validity
        public static bool IsTokenValid(string key)
        {
            var token = DataAccessFactory.TokenData().Get(key);
            return token != null && token.ExpiredAt > DateTime.Now;
        }

        // 🔹 Logout (delete token)
        public static bool Logout(string key)
        {
            var token = DataAccessFactory.TokenData().Get(key);
            if (token != null)
            {
                DataAccessFactory.TokenData().Delete(key);
                return true;
            }
            return false;
        }
    }
}
