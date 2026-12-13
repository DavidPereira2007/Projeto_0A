using BackEnd.Repository;
namespace BackEnd.Services;

public class TopicService
{
    private readonly RepositoryService _repository;

    public TopicService(RepositoryService repository)
    {
        _repository = repository;
    }

    public void Create_Topic(Study study, Topic topic)
    {
        // Validations

        // Call Repository
        _repository.CreateTopic(study, topic);
    }

    public void Delete_Topic(Study study, Topic topic)
    {
        // Validations

        // Call Repository
        _repository.DeleteTopic(study, topic);
    }

    public void Modify_Topic(Study study, Topic oldtopic, Topic newtopic)
    {
        // validations

        // Call Repository
        _repository.ModifyTopic(study, oldtopic, newtopic);
    }
}