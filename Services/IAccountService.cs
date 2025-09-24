using MobileApi.Entities;
using MobileApi.Models;

namespace MobileApi.Services
{
    public interface IAccountService
    {

        Task<LoginResponse> RegisterEmployee(RegisterEmployeeDto employeeDto);

        Task<LoginResponse> LoginEmployee(LoginDto loginDto);


        Task<Response> ChangeProfilePicture(ChangeProfilePictureDto profilePictureDto);

        Task<Response> AddEmployeeUser(UserDto userDto);
    }
}
