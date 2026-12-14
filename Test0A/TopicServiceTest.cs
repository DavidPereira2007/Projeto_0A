using BackEnd.Services;
using BackEnd.Repository;

namespace Test0A;

public class TopicServiceTest
{
    private readonly TopicService _service;
    private readonly RepositoryService _repository;

    public TopicServiceTest()
    {
        _repository = new RepositoryService(new InMemoryRepository<User>());
        _service = new TopicService(_repository);
    }

    [Fact]
    public void Create_Topic_WhenNameDoesNotExist_AddsTopicToStudy()
    {
        var study = new Study { Name = "Mathematics" };
        var topic = new Topic { Name = "Equations", Description = "Algebra" };
        _repository.CreateStudy(study);

        _service.Create_Topic(study, topic);

        var savedTopic = Assert.Single(_repository.GetAllTopics(study));
        Assert.Equal(topic.Id, savedTopic.Id);
        Assert.Equal(topic.Name, savedTopic.Name);
    }

    [Fact]
    public void Create_Topic_WhenNameAlreadyExists_DoesNotAddDuplicate()
    {
        var study = new Study { Name = "Mathematics" };
        var existingTopic = new Topic { Name = "Equations" };
        _repository.CreateStudy(study);
        _repository.CreateTopic(study, existingTopic);

        _service.Create_Topic(study, new Topic { Name = existingTopic.Name });

        Assert.Equal(existingTopic.Id, Assert.Single(_repository.GetAllTopics(study)).Id);
    }

    [Fact]
    public void Delete_Topic_WhenTopicExists_RemovesTopicFromStudy()
    {
        var study = new Study { Name = "Mathematics" };
        var topic = new Topic { Name = "Equations" };
        _repository.CreateStudy(study);
        _repository.CreateTopic(study, topic);

        _service.Delete_Topic(study, topic);

        Assert.Empty(_repository.GetAllTopics(study));
    }

    [Fact]
    public void Delete_Topic_WhenTopicDoesNotExist_LeavesTopicsUnchanged()
    {
        var study = new Study { Name = "Mathematics" };
        var existingTopic = new Topic { Name = "Equations" };
        _repository.CreateStudy(study);
        _repository.CreateTopic(study, existingTopic);

        _service.Delete_Topic(study, new Topic { Name = "Functions" });

        Assert.Equal(existingTopic.Id, Assert.Single(_repository.GetAllTopics(study)).Id);
    }

    [Fact]
    public void Modify_Topic_WhenTopicExists_ReplacesTopic()
    {
        var study = new Study { Name = "Mathematics" };
        var oldTopic = new Topic { Name = "Equations", Description = "Algebra" };
        var newTopic = new Topic { Name = "Equations", Description = "Linear equations" };
        _repository.CreateStudy(study);
        _repository.CreateTopic(study, oldTopic);

        _service.Modify_Topic(study, oldTopic, newTopic);

        var savedTopic = Assert.Single(_repository.GetAllTopics(study));
        Assert.Equal(newTopic.Id, savedTopic.Id);
        Assert.Equal(newTopic.Description, savedTopic.Description);
    }

    [Fact]
    public void Modify_Topic_WhenTopicDoesNotExist_LeavesTopicsUnchanged()
    {
        var study = new Study { Name = "Mathematics" };
        var existingTopic = new Topic { Name = "Equations" };
        _repository.CreateStudy(study);
        _repository.CreateTopic(study, existingTopic);

        _service.Modify_Topic(study, new Topic { Name = "Functions" }, new Topic { Name = "Calculus" });

        Assert.Equal(existingTopic.Id, Assert.Single(_repository.GetAllTopics(study)).Id);
    }
}