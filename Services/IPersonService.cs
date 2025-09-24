using MobileApi.Entities;
using MobileApi.Models;

namespace MobileApi.Services
{
    public interface IPersonService
    {

        Person? GetPersonByImage(byte[] newImage);

        Person? GetPersonById(int id);

        bool ValidatePersonByImage(byte[] newImage, Person person);

        Response SetPersonSign(int personId, PersonSignType signType);




    }
}
