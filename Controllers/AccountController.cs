using Microsoft.AspNetCore.Mvc;
using MobileApi.Data;
using MobileApi.Entities;
using MobileApi.Models;
using MobileApi.Services;
using System.Threading.Tasks;

namespace MobileApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IPersonService _personService;
        public AccountController( IAccountService accountService, IPersonService personService)
        {
            _accountService = accountService;
            _personService = personService;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterEmployeeDto employeeDto)
        {
            var result = new LoginResponse();
            var basicResponse = new BasicResponse();
            if (ModelState.IsValid)
            {

                result = await _accountService.RegisterEmployee(employeeDto);
                if (result.IsSuccessd)
                {

                    if (result.Person != null && result.User != null)
                    {

                        var model = new PersonModel(result.Person, result.User);
                        basicResponse.data = model;
                        basicResponse.message = "User registered successfully";
                    }
                }
                basicResponse.isSuccess = result.IsSuccessd;
                basicResponse.errors = result.Errors;
                return Ok(basicResponse);

            }
            return BadRequest();

        }




        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = new LoginResponse();
            var basicResponse = new BasicResponse();

            if (ModelState.IsValid)
            {
                result = await _accountService.LoginEmployee(loginDto);
                if (result.IsSuccessd)
                {
                    if (result.Person != null && result.User != null)
                    {
                        
                        var model = new PersonModel(result.Person, result.User);
                        basicResponse.data = model;
                        basicResponse.message = "User Login successfully";
                    }
                }
                basicResponse.isSuccess = result.IsSuccessd;
                basicResponse.errors = result.Errors;
                return Ok(basicResponse);
            }
            return BadRequest();

        }




        [HttpPost("MarkAttendance")]
        public IActionResult MarkAttendance([FromForm] AttendanceLeaveDto dto)
        {
            var result = new Response();
            var basicResponse = new BasicResponse();
            if (ModelState.IsValid)
            {

                var imageBytes = dto.GetImageBytes();

                var person = _personService.GetPersonById(dto.EmployeeId);
                if (person != null)
                {
                    var imageValidateResult = _personService.ValidatePersonByImage(imageBytes, person);
                    if (imageValidateResult)
                    {
                        // mark attendance here
                        result = _personService.SetPersonSign(person.Id, PersonSignType.Attendance);
                        if (result.IsSuccessd)
                        {
                            basicResponse.SetResponse(result, "Employee Leave Saved successfully.", person.Name);
                            return Ok(basicResponse);
                        }
                    }
                    else
                        result.AddError("Employee Image Not Match");
                }
                else
                    result.AddError("Employee Not Found");

                basicResponse.SetResponse(result);
                return Ok(basicResponse);

            }
            return BadRequest();
        }



        [HttpPost("MarkLeave")]
        public IActionResult MarkLeave([FromForm] AttendanceLeaveDto dto)
        {
            var result = new Response();
            var basicResponse = new BasicResponse();
            if (ModelState.IsValid)
            {
                var imageBytes = dto.GetImageBytes();
                var person = _personService.GetPersonById(dto.EmployeeId);
                if (person != null)
                {
                    var imageValidateResult = _personService.ValidatePersonByImage(imageBytes, person);
                    if (imageValidateResult)
                    {
                        // mark leave here
                        result = _personService.SetPersonSign(person.Id, PersonSignType.Leave);
                        if (result.IsSuccessd)
                        {
                            basicResponse.SetResponse(result, "Employee Leave Saved successfully.", person.Name);
                            return Ok(basicResponse);
                        }
                    }
                    else
                        result.AddError("Employee Image Not Match");
                }
                else
                    result.AddError("Employee Not Found");

                basicResponse.SetResponse(result);
                return Ok(basicResponse);
            }
            return BadRequest();
        }



        [HttpPost("ChangeProfilePicture")]
        public async Task<IActionResult> ChangeProfilePicture([FromForm] ChangeProfilePictureDto dto)
        {
            var result = new Response();
            var basicResponse = new BasicResponse();
            if (ModelState.IsValid)
            {

                result = await _accountService.ChangeProfilePicture(dto);
                if (result.IsSuccessd)
                {
                    var imagebytes = dto.GetImageBytes();
                    basicResponse.message = "Employee Profile Picture Changed successfully.";
                    basicResponse.data = imagebytes;
                }
                basicResponse.isSuccess = result.IsSuccessd;
                basicResponse.errors = result.Errors;
                return Ok(basicResponse);
            }

            return BadRequest();
        }







        private Dictionary<string, string[]> GetModelstateErrors()
        {
            var errors = ModelState
                .Where(ms => ms.Value.Errors.Count > 0)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray());
            return errors;
        }

    }
}
