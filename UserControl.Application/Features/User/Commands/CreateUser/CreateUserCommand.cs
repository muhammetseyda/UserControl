using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<ResultResponse<string>>
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Mail { get; set; }
        public string? Adresi { get; set; }
    }
}
