using FaceRecognitionDotNet;
using MobileApi.Entities;

namespace MobileApi.Services
{
    public class FaceRecognitionService : IFaceRecognitionService
    {
        private readonly FaceRecognition _faceRecognition;


        public FaceRecognitionService()
        {
            var modelPath = Path.Combine(Directory.GetCurrentDirectory(), "Dlib");
            _faceRecognition = FaceRecognition.Create(modelPath);
        }



        public Person? GetPersonByFace(byte[] imgData, List<Person> persons)
        {
            Person? _person = null;

            var tempNewPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".jpg");
            File.WriteAllBytes(tempNewPath, imgData);

            using var newImg = FaceRecognition.LoadImageFile(tempNewPath);
            var newEncodings = _faceRecognition.FaceEncodings(newImg).FirstOrDefault();

            File.Delete(tempNewPath);

            if (newEncodings != null)
            {
                foreach (var person in persons)
                {
                    tempNewPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".jpg");
                    File.WriteAllBytes(tempNewPath, person.FaceImage);
                    using var storedImg = FaceRecognition.LoadImageFile(tempNewPath);
                    var storedEncodings = _faceRecognition.FaceEncodings(storedImg).FirstOrDefault();
                    File.Delete(tempNewPath);

                    if (storedEncodings == null)
                        continue;

                    bool match = FaceRecognition.CompareFace(newEncodings, storedEncodings);
                    if (match)
                    {
                        _person = person;
                        break;
                    }
                }
            }

            return _person;
        }
    }
}
