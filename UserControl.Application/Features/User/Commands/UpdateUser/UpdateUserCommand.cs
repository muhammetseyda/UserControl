using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<ResultResponse<string>>
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Mail { get; set; }
        public string? Adresi { get; set; }
    }
}
