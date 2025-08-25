using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Queries.GetByIdUser
{
    public class GetByIdUserQueryHandler : IRequestHandler<GetByIdUserQuery, ResultResponse<UserDto>>
    {
        private readonly IUserRepository _userRepository;

        public GetByIdUserQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<UserDto>> Handle(GetByIdUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(request.Id);
                if (user is null)
                    return ResultResponse<UserDto>.Failure(ErrorCodes.NotFound, "Kullanıcı bulunamadı.");
                var result = Mapping.UserMapping.ToDto(user);
                return ResultResponse<UserDto>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return ResultResponse<UserDto>.Failure(ErrorCodes.Exception,"Bir hata oluştu.");
            }
        }
    }
}
