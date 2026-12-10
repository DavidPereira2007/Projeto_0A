using BackEnd.Repository;

namespace Test0A;

public class RepositoryTest
{

    // Test for RepositoryService
    // STUDY METHODS
    [Fact]
    public void CreateRepositoryService_WithValidRepository_ShouldNotThrowException()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);
        Assert.NotNull(service);
    }

    [Fact]
    public void CreateStudy_ShouldAddStudyToUser()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);

        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        service.CreateStudy(study);
        var studies = service.GetAllStudies();

        Assert.Contains(study, studies);
    }

    [Fact]
    public void DeleteStudy_ShouldRemoveStudyFromUser()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);

        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        service.CreateStudy(study);
        service.DeleteStudy(study);
        var studies = service.GetAllStudies();

        Assert.DoesNotContain(study, studies);
    }

    [Fact]
    public void ModifyStudy_ShouldUpdateStudyInUser()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);

        var oldStudy = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        service.CreateStudy(oldStudy);

        var newStudy = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Geometry",
            StudyTime = DateTime.UtcNow.AddDays(1)
        };

        var modifiedStudy = service.ModifyStudy(oldStudy, newStudy);
        var studies = service.GetAllStudies();

        Assert.Contains(newStudy, studies);
        Assert.DoesNotContain(oldStudy, studies);
        Assert.Equal(newStudy, modifiedStudy);
    }

    // TOPICS METHODS
    [Fact]
    public void CreateTopic_ShouldAddTopicToStudy()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);

        var study = new Study
        {
            Id = 1,
            Name = "Mathematics",
            Description = "Algebra",
            StudyTime = DateTime.UtcNow
        };

        service.CreateStudy(study);

        var topic = new Topic
        {
            Id = 1,
            Name = "Equations",
            Description = "First-degree equations"
        };

        service.CreateTopic(study, topic);
        var studies = service.GetAllStudies();
        var retrievedStudy = Assert.Single(studies);
        var topics = retrievedStudy.TopicList;

        Assert.Contains(topic, topics);
    }

    [Fact]
    public void CreateTopic_ShouldNotAddTopicToNonExistentStudy()
    {
        var repository = new JsonRepository<User>("test.json");
        var service = new RepositoryService(repository);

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

        service.CreateTopic(nonExistentStudy, topic);
        var studies = service.GetAllStudies();

        // The topic should not be added to any study since the study does not exist
        foreach (var study in studies)
        {
            Assert.DoesNotContain(topic, study.TopicList);
        }
    }
}
