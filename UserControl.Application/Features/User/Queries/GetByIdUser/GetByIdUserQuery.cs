using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Queries.GetByIdUser
{
    public class GetByIdUserQuery : IRequest<ResultResponse<UserDto>>
    {
        public int Id { get; set; }

        public GetByIdUserQuery(int id)
        {
            Id = id;
        }
    }
}
