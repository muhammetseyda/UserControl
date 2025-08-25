using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Queries.GetAllUser
{
    public class GetAllUserQuery : IRequest<ResultResponse<List<UserDto>>>
    {
    }
}
