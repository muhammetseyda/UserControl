using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Features.User.Commands.CreateUser;
using UserControl.Application.Features.User.Commands.UpdateUser;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Domain.Entities;

namespace UserControl.Application.Mapping
{
    public static class UserMapping
    {
        public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Ad = user.Ad,
                Soyad = user.Soyad,
                Mail = user.Mail,
                Adresi = user.Adresi
            };

        }
        public static List<UserDto> ToDtoList(List<User> users)
        {
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Ad = u.Ad,
                Soyad = u.Soyad,
                Mail = u.Mail,
                Adresi = u.Adresi
            }).ToList();
        }


        public static User ToEntity(CreateUserCommand cmd)
        {
            return new User
            {
                Ad = cmd.Ad,
                Soyad = cmd.Soyad,
                Mail = cmd.Mail,
                Adresi = cmd.Adresi
            };
        }

        public static User UpdateEntity(User user, UpdateUserCommand cmd)
        {
            user.Ad = cmd.Ad;
            user.Soyad = cmd.Soyad;
            user.Mail = cmd.Mail;
            user.Adresi = cmd.Adresi;
            return user;
        }
    }
}


