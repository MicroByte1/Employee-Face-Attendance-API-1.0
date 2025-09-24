using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MobileApi.Data;
using MobileApi.Entities;
using MobileApi.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MobileApi.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationContext _context;

        private readonly UserManager<User> _userManager;

        private readonly SignInManager<User> _signInManager;

        public AccountService(ApplicationContext context, UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        

        public async Task<LoginResponse> RegisterEmployee(RegisterEmployeeDto employeeDto)
        {
            var response = new LoginResponse();

            try
            {
                var entity = employeeDto.GetPersonEntity();
                _context.Persons.Add(entity);
                _context.SaveChanges();

                var curPerson = _context.Persons.FirstOrDefault(x => x.Id == entity.Id);
                if (curPerson != null)
                {
                    // add employee user
                    employeeDto.Name = curPerson.Name;
                    employeeDto.EmployeeId = curPerson.Id;
                    employeeDto.ExpirationDate = DateTime.Now.AddYears(1);
                    employeeDto.IsActive = true;
                    var addUserResult = await AddEmployeeUser(employeeDto);
                    if (addUserResult.IsSuccessd)
                    {
                        response.IsSuccessd = true;
                        response.Person = curPerson;
                        response.User = _context.Users.FirstOrDefault(x => x.UserName == employeeDto.Username);

                    }
                    else
                    {
                        _context.Remove(curPerson);
                        _context.SaveChanges();
                        response.Errors.AddRange(addUserResult.Errors);
                        return response;
                    }
                }

                
            }
            catch (Exception ex)
            {
                response.AddError("Error while saving person data to Database");
                response.AddError(ex.Message);
            }

            return response;
        }




        public async Task<Response> AddEmployeeUser(UserDto userDto)
        {
            var response = new Response();

            try
            {
                var user = await _userManager.FindByNameAsync(userDto.Username);
                // 
                if (user == null)
                {
                    var _user = new User
                    {
                        Name = userDto.Name,
                        UserName = userDto.Username,
                        ExpirationDate = (DateTime)userDto.ExpirationDate,
                        IsAvtive = (bool)userDto.IsActive,
                        PersonId = (int)userDto.EmployeeId,

                    };
                    var result = await _userManager.CreateAsync(_user, userDto.Password);
                    if (result.Succeeded)
                    {
                        response.IsSuccessd = true;
                        return response;
                    }

                }
                response.AddError($"User is Already Registerd..");
            }
            catch (Exception)
            {

                throw;
            }


            return response;
        }

        public async Task<LoginResponse> LoginEmployee(LoginDto loginDto)
        {
            var response = new LoginResponse();

            var user = await _userManager.FindByNameAsync(loginDto.username);

            if (user != null)
            {
                var checkPassword = await _signInManager.CheckPasswordSignInAsync(user, loginDto.password, false);

                if (checkPassword.Succeeded)
                {
                    /*
                    var userroles = await _userManager.GetRolesAsync(user);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.UserName),
                        new Claim(ClaimTypes.Email, user.Email?? ""),
                        new Claim(ClaimTypes.NameIdentifier, user.Id),
                        new Claim(ClaimTypes.GivenName, user.Name),
                    };
                    foreach (var role in userroles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    var identity = new ClaimsIdentity(claims);
                    var prencipals = new ClaimsPrincipal(identity);

                    await _signInManager.SignInWithClaimsAsync(user, true, claims);*/
                    response.Person = _context.Persons.FirstOrDefault(x => x.Id == user.PersonId);
                    response.User = user;
                    response.IsSuccessd = true;
                    return response;
                }
            }
            response.AddError($"Username or Password Incorrect");

            return response;
        }

        public async Task<Response> ChangeProfilePicture(ChangeProfilePictureDto profilePictureDto)
        {
            var response = new Response();
            var employee = await _context.Persons.FirstOrDefaultAsync(x => x.Id == profilePictureDto.EmployeeId);

            if (employee != null)
            {
                var newImageBytes = profilePictureDto.GetImageBytes();
                if (!newImageBytes.IsNullOrEmpty())
                {
                    try
                    {
                        employee.FaceImage = newImageBytes;
                        _context.SaveChanges();
                        response.IsSuccessd = true;
                        return response;
                    }
                    catch (Exception)
                    {
                    }
                }
                response.AddError($"Error while update employee profile picture : {profilePictureDto.EmployeeId}");
            }
            else
            {
                response.AddError($"Can not find any Employee with id : {profilePictureDto.EmployeeId}");
            }


            return response;
        }
    }



}
