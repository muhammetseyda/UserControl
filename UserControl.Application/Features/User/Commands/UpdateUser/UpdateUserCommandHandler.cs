using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ResultResponse<string>>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<string>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(request.Id);
                if (user is null)
                {
                    return ResultResponse<string>.Failure(ErrorCodes.NotFound,"Kullanıcı bulunamadı.");
                }
                await _userRepository.Update(Mapping.UserMapping.UpdateEntity(user, request));
                return ResultResponse<string>.SuccessResult(user.Id.ToString(), "Kullanıcı başarıyla güncellendi.");    
            }
            catch (Exception ex)
            {
                return ResultResponse<string>.Failure(ErrorCodes.Exception, "Bir hata oluştu.");
            }
        }
    }
}
