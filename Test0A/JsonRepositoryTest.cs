using BackEnd.Repository;

namespace Test0A;

public class JsonRepositoryTest
{
    // Test for JsonRepository
    [Fact]
    public void SaveData_ThenLoadData_ReturnsSavedUser()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        var studyTime = new DateTime(2026, 12, 10, 15, 0, 0, DateTimeKind.Utc);
        var user = new User
        {
            StudyList =
            [
                new Study
                {
                    Id = 1,
                    Name = "Mathematics",
                    Description = "Algebra",
                    StudyTime = studyTime,
                    TopicList =
                    [
                        new Topic
                        {
                            Id = 2,
                            Name = "Equations",
                            Description = "First-degree equations"
                        }
                    ]
                }
            ]
        };

        try
        {
            var repository = new JsonRepository<User>(filePath);

            repository.SaveData(user);
            var loadedUser = repository.LoadData();

            Assert.NotNull(loadedUser);
            var loadedStudy = Assert.Single(loadedUser.StudyList);
            Assert.Equal(1, loadedStudy.Id);
            Assert.Equal("Mathematics", loadedStudy.Name);
            Assert.Equal("Algebra", loadedStudy.Description);
            Assert.Equal(studyTime, loadedStudy.StudyTime);

            var loadedTopic = Assert.Single(loadedStudy.TopicList);
            Assert.Equal(2, loadedTopic.Id);
            Assert.Equal("Equations", loadedTopic.Name);
            Assert.Equal("First-degree equations", loadedTopic.Description);
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    [Fact]
    public void LoadData_WhenFileDoesNotExist_ReturnsNull()
    {
        var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");
        var repository = new JsonRepository<User>(filePath);

        Assert.Null(repository.LoadData());
    }
}
