using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserControl.Application.Features.User.DTOs.User;
using UserControl.Application.Interfaces.Repositories;
using UserControl.Application.Shared;

namespace UserControl.Application.Features.User.Queries.GetAllUser
{
    public class GetAllUserQueryHandler : IRequestHandler<GetAllUserQuery,ResultResponse<List<UserDto>>>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUserQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ResultResponse<List<UserDto>>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var users = await _userRepository.GetAllAsync();
                if (users.Count == 0)
                    return ResultResponse<List<UserDto>>.Failure(ErrorCodes.NotFound,"Kullanıcı bulunamadı.");
                var result = Mapping.UserMapping.ToDtoList(users);
                return ResultResponse<List<UserDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return ResultResponse<List<UserDto>>.Failure(ErrorCodes.Exception,"Bir hata oluştu");
            }
        }
    }
}
