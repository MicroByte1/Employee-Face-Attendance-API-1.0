using MobileApi.Entities;

namespace MobileApi.Services
{
    public interface IFaceRecognitionService
    {
        Person? GetPersonByFace(byte[] imgData, List<Person> persons);

    }
}
