using BackEnd.Repository;
namespace BackEnd.Services;

public class TopicService
{
    private readonly RepositoryService _repository;

    public TopicService(RepositoryService repository)
    {
        _repository = repository;
    }

    // TOPICS METHOD
    public void Create_Topic(Study study, Topic topic)
    {
        List<Topic> topics = _repository.GetAllTopics(study);
        if (topics != null) // Valida se lista existe
        {
            Topic? topicname = topics.Find(e => e.Name == topic.Name);

            if (topicname == null) // Valida se existe um topic com esse nome
            {
                // Não existe um topic com esse nome
                // Call Repository
                _repository.CreateTopic(study, topic);
            }
        }
        
    }

    public void Delete_Topic(Study study, Topic topic)
    {
        List<Topic> topics = _repository.GetAllTopics(study);
        if (topics != null) // Valida se lista existe
        {
            Topic? topicname = topics.Find(e => e.Name == topic.Name);

            if (topicname != null) // Valida se existe um topic com esse nome
            {
                // Existe
                // Call Repository
                _repository.DeleteTopic(study, topic);
            }
        }
        
    }

    public void Modify_Topic(Study study, Topic oldtopic, Topic newtopic)
    {
        List<Topic> topics = _repository.GetAllTopics(study);
        if (topics != null) // Valida se lista existe
        {
            Topic? topicname = topics.Find(e => e.Name == oldtopic.Name);

            if (topicname != null) // Valida se existe um topic com esse nome
            {
                // Existe
                // Call Repository
                _repository.ModifyTopic(study, oldtopic, newtopic);
            }
        }
        
    }

    public List<Topic> GetTopics(Study study)
    {
        return _repository.GetAllTopics(study);
    }

    public Topic? GetTopic(Study study,string TopicName)
    {
        return _repository.GetTopic(study, TopicName);
    }
}