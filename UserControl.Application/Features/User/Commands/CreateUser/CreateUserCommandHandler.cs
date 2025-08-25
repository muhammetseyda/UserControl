using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResultResponse<string>>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<string>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = Mapping.UserMapping.ToEntity(request);
                await _userRepository.Create(user);
                return ResultResponse<string>.SuccessResult(user.Id.ToString(),"Kullanıcı başarıyla oluşturuldu.");
            }
            catch (Exception ex)
            {
                return ResultResponse<string>.Failure(ErrorCodes.Exception,"Bir hata oluştu.");
            }
        }
    }
}
