using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<ResultResponse<string>>
    {
        public int Id { get; set; }

        public DeleteUserCommand(int id)
        {
            Id = id;
        }
    }
}
