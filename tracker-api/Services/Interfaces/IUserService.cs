using TrackerApi.Dto;
using TrackerApi.Dto.Settings;

namespace TrackerApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<UsersResponseDto> GetAllUsersAsync();
    }
}
