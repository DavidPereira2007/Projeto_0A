using BackEnd.Services;
using BackEnd.Repository;

namespace Test0A;

public class StudyServiceTest : IDisposable
{
    private readonly string _filePath;
    private readonly StudyService _service;
    private readonly RepositoryService _repository;

    public StudyServiceTest()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        _repository = new RepositoryService(new JsonRepository<User>(_filePath));
        _service = new StudyService(_repository);
    }


    public void Dispose()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }
}