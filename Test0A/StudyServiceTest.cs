using BackEnd.Services;
using BackEnd.Repository;

namespace Test0A;

public class StudyServiceTest
{
    private readonly StudyService _service;
    private readonly RepositoryService _repository;

    public StudyServiceTest()
    {
        _repository = new RepositoryService(new InMemoryRepository<User>());
        _service = new StudyService(_repository);
    }

    [Fact]
    public void Create_Study_WhenNameDoesNotExist_AddsStudy()
    {
        var study = new Study { Name = "Mathematics", Description = "Algebra" };

        _service.Create_Study(study);

        var savedStudy = Assert.Single(_repository.GetAllStudies());
        Assert.Equal(study.Id, savedStudy.Id);
        Assert.Equal(study.Name, savedStudy.Name);
    }

    [Fact]
    public void Create_Study_WhenNameAlreadyExists_DoesNotAddDuplicate()
    {
        var existingStudy = new Study { Name = "Mathematics" };
        _repository.CreateStudy(existingStudy);

        _service.Create_Study(new Study { Name = existingStudy.Name });

        Assert.Equal(existingStudy.Id, Assert.Single(_repository.GetAllStudies()).Id);
    }

    [Fact]
    public void Delete_Study_WhenStudyExists_RemovesStudy()
    {
        var study = new Study { Name = "Mathematics" };
        _repository.CreateStudy(study);

        _service.Delete_Study(study);

        Assert.Empty(_repository.GetAllStudies());
    }

    [Fact]
    public void Delete_Study_WhenStudyDoesNotExist_LeavesStudiesUnchanged()
    {
        var existingStudy = new Study { Name = "Mathematics" };
        _repository.CreateStudy(existingStudy);

        _service.Delete_Study(new Study { Name = "Physics" });

        Assert.Equal(existingStudy.Id, Assert.Single(_repository.GetAllStudies()).Id);
    }

    [Fact]
    public void Modify_Study_WhenStudyExists_ReplacesStudy()
    {
        var oldStudy = new Study { Name = "Mathematics", Description = "Algebra" };
        var newStudy = new Study { Name = "Mathematics", Description = "Geometry" };
        _repository.CreateStudy(oldStudy);

        _service.Modify_Study(oldStudy, newStudy);

        var savedStudy = Assert.Single(_repository.GetAllStudies());
        Assert.Equal(newStudy.Id, savedStudy.Id);
        Assert.Equal(newStudy.Description, savedStudy.Description);
    }

    [Fact]
    public void Modify_Study_WhenStudyDoesNotExist_LeavesStudiesUnchanged()
    {
        var existingStudy = new Study { Name = "Mathematics" };
        _repository.CreateStudy(existingStudy);

        _service.Modify_Study(new Study { Name = "Physics" }, new Study { Name = "Physics 2" });

        Assert.Equal(existingStudy.Id, Assert.Single(_repository.GetAllStudies()).Id);
    }
}