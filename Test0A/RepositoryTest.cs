using BackEnd.Repository;

namespace Test0A;

public class RepositoryTest : IDisposable
{
    private readonly string _filePath;
    private readonly RepositoryService _service;

    public RepositoryTest()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        _service = new RepositoryService(new JsonRepository<User>(_filePath));
    }

    public void Dispose()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }

    [Fact]
    public void CreateRepositoryService_WithValidRepository_ShouldNotThrowException()
    {
        var repository = new JsonRepository<User>(_filePath);
        var service = new RepositoryService(repository);

        Assert.NotNull(service);
    }

    [Fact]
    public void CreateStudy_ShouldAddStudyToUser()
    {
        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        _service.CreateStudy(study);
        var studies = _service.GetAllStudies();

        Assert.Equal(study.Id, Assert.Single(studies).Id);
    }

    [Fact]
    public void DeleteStudy_ShouldRemoveStudyFromUser()
    {
        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        _service.CreateStudy(study);
        _service.DeleteStudy(study);

        Assert.Empty(_service.GetAllStudies());
    }

    [Fact]
    public void ModifyStudy_ShouldUpdateStudyInUser()
    {
        var oldStudy = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        _service.CreateStudy(oldStudy);

        var newStudy = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Geometry",
            StudyTime = DateTime.UtcNow.AddDays(1)
        };

        var modifiedStudy = _service.ModifyStudy(oldStudy, newStudy);
        var studies = _service.GetAllStudies();

        var savedStudy = Assert.Single(studies);
        Assert.Equal(newStudy.Description, savedStudy.Description);
        Assert.Equal(newStudy, modifiedStudy);
    }

    [Fact]
    public void CreateTopic_ShouldAddTopicToStudy()
    {
        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        _service.CreateStudy(study);

        var topic = new Topic
        {
            Id = 1,
            Name = "Equations",
            Description = "First-degree equations"
        };

        _service.CreateTopic(study, topic);
        var studies = _service.GetAllStudies();
        var retrievedStudy = Assert.Single(studies);
        var topics = retrievedStudy.TopicList;

        Assert.Equal(topic.Id, Assert.Single(topics).Id);
    }

    [Fact]
    public void CreateTopic_ShouldNotAddTopicToNonExistentStudy()
    {
        var nonExistentStudy = new Study
        {
            Id = 999,
            Name = "NonExistent",
            Description = "This study does not exist",
            StudyTime = DateTime.UtcNow
        };

        var topic = new Topic
        {
            Id = 1,
            Name = "Equations",
            Description = "First-degree equations"
        };

        _service.CreateTopic(nonExistentStudy, topic);

        Assert.Empty(_service.GetAllStudies());
    }

    [Fact]
    public void DeleteTopic_ShouldRemoveTopicFromStudy()
    {
        var study = new Study { Id = 1, Name = "Mathematics" };
        var topic = new Topic { Id = 1, Name = "Equations" };
        _service.CreateStudy(study);
        _service.CreateTopic(study, topic);

        _service.DeleteTopic(study, topic);

        Assert.Empty(Assert.Single(_service.GetAllStudies()).TopicList);
    }

    [Fact]
    public void ModifyTopic_ShouldUpdateTopicInStudy()
    {
        var study = new Study { Id = 1, Name = "Mathematics" };
        var oldTopic = new Topic { Id = 1, Name = "Equations" };
        var newTopic = new Topic { Id = 1, Name = "Linear equations" };
        _service.CreateStudy(study);
        _service.CreateTopic(study, oldTopic);

        var modifiedTopic = _service.ModifyTopic(study, oldTopic, newTopic);

        Assert.Equal(newTopic, modifiedTopic);
        Assert.Equal("Linear equations", Assert.Single(Assert.Single(_service.GetAllStudies()).TopicList).Name);
    }
}
