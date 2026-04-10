using TrackerApi.Dto;
using TrackerApi.Dto.Settings;
using TrackerApi.Models;
using TrackerApi.Persistance;
using TrackerApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TrackerApi.Services
{
    public class UserService(AppDbContext _appDbContext) : IUserService
    {
        public async Task<UsersResponseDto> GetAllUsersAsync()
        {
            var usersResponseObj = new UsersResponseDto();
            try
            {
                var invoices = from inv in await _appDbContext.Users.ToListAsync()
                               select UserModelToDto(inv);
                usersResponseObj.UsersData = invoices.ToList();
                usersResponseObj.Message = "Ok";
            }
            catch (Exception ex)
            {
                usersResponseObj.Message = ex.Message + " | " + ex.StackTrace + " | " + ex.Source;
            }
            return usersResponseObj;
        }

        private UserDto UserModelToDto(UserModel user)
        {
            return new UserDto()
            {
                 Email = user.Email,
                     Id = user.UserId                      
            };
        }
    }
}
