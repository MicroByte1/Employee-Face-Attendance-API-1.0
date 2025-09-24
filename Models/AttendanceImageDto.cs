using System.ComponentModel.DataAnnotations;

namespace MobileApi.Models
{
    public class AttendanceImageDto
    {

        public IFormFile Img { get; set; }

        public byte[] GetImageBytes()
        {
            if (Img != null && Img.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                Img.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
            return new byte[0];
        }

    }

    public class AttendanceLeaveDto : AttendanceImageDto
    {
        [Required(ErrorMessage = "Employee Id Is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please enter valid Employee Id")]
        public int EmployeeId { get; set; }
    }


    public class ChangeProfilePictureDto : AttendanceImageDto
    {
        [Required(ErrorMessage = "Employee Id Is Required")]
        [Range(1, int.MaxValue, ErrorMessage ="Please enter valid Employee Id")]
        public int EmployeeId { get; set; }




    }

}
