using MediatR;
using MediatR.Pipeline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, ResultResponse<string>>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<string>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(request.Id);
                if (user is null)
                {
                    return ResultResponse<string>.Failure(ErrorCodes.NotFound, "Kullanıcı bulunamadı");
                }
                await _userRepository.Delete(user);
                return ResultResponse<string>.SuccessResult(user.Id.ToString(), "Kullanıcı başarıyla silindi");
            }
            catch (Exception ex)
            {
                return ResultResponse<string>.Failure(ErrorCodes.Exception,"Bir hata oluştu");
            }
        }
    }
}
