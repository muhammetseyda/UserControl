using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserControl.Application.Features.User.Commands.CreateUser;
using UserControl.Application.Features.User.Commands.DeleteUser;
using UserControl.Application.Features.User.Commands.UpdateUser;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Application.Features.User.Queries.GetAllUser;
using UserControl.Application.Features.User.Queries.GetByIdUser;

namespace UserControl.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseController
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUser()
        {
            var query = new GetAllUserQuery();
            var result = await _mediator.Send(query);
            return CreateResponse(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var query = new GetByIdUserQuery(id);
            var result = await _mediator.Send(query);
            return CreateResponse(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserCommand dto)
        {
            var command = new CreateUserCommand
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Adresi = dto.Adresi,
                Mail = dto.Mail
            };
            var result = await _mediator.Send(dto);
            return CreateResponse(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserCommand dto)
        {
            var command = new UpdateUserCommand
            {
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Adresi = dto.Adresi,
                Mail = dto.Mail
            };
            var result = await _mediator.Send(dto);
            return CreateResponse(result);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteUserCommand(id);
            var result = await _mediator.Send(command);
            return CreateResponse(result);
        }
    }
}
