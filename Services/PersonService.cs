using MobileApi.Data;
using MobileApi.Entities;
using MobileApi.Models;

namespace MobileApi.Services
{
    public class PersonService : IPersonService
    {
        private readonly ApplicationContext _context;

        private readonly IFaceRecognitionService _faceRecognitionService;
        public PersonService(ApplicationContext context, IFaceRecognitionService faceRecognitionService)
        {
            _context = context;
            _faceRecognitionService = faceRecognitionService;
        }

        public Person? GetPersonById(int id)
        {
            return _context.Persons.FirstOrDefault(x => x.Id == id);
        }

        public Person? GetPersonByImage(byte[] newImage)
        {
            var allPersons = _context.Persons.ToList();

            try
            {
                return _faceRecognitionService.GetPersonByFace(newImage, allPersons);
            }
            catch (Exception)
            {
                return null;
                throw;
            }

        }

        public Response SetPersonSign(int personId, PersonSignType signType)
        {
            var response = new Response();

            var person = _context.Persons.FirstOrDefault(x => x.Id == personId);
            if (person != null)
            {
                var sign = new PersonSign();
                if (signType == PersonSignType.Attendance)
                {
                    sign = new PersonAttendance()
                    {
                        PersonId = personId,
                        SignTime = DateTime.Now
                    };
                }
                else if (signType == PersonSignType.Leave)
                {
                    sign = new PersonLeave()
                    {
                        PersonId = personId,
                        SignTime = DateTime.Now
                    };
                }
                try
                {
                    if (sign.PersonId != 0)
                    {
                        _context.PersonSigns.Add(sign);
                        _context.SaveChanges();
                        response.IsSuccessd = true;
                        return response;
                    }
                    
                }
                catch (Exception)
                {
                    response.AddError($"Sign Not Saved");
                }
                
            }
            else
            {
                response.AddError($"Employee Not Found");
            }

            return response;
        }

        public bool ValidatePersonByImage(byte[] newImage, Person person)
        {
            var allPersons = new List<Person>();
            allPersons.Add(person);

            try
            {
                var _person = _faceRecognitionService.GetPersonByFace(newImage, allPersons);
                if (_person != null && _person.Id == person.Id)
                    return true;
            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }
    }
}
