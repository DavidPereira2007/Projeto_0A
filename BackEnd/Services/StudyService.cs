using BackEnd.Repository;
namespace BackEnd.Services;

public class StudyService
{
    private readonly RepositoryService _repository;

    public StudyService(RepositoryService repository)
    {
        _repository = repository;
    }

    // STUDY METHODS
    public void Create_Study(Study study)
    {
        // Validations

        // Call Repository
        _repository.CreateStudy(study);
    }

    public void Delete_Study(Study study)
    {
        // Validations

        // Call Repository
        _repository.DeleteStudy(study);
    }

    public void Modify_Study(Study oldStudy, Study newStudy)
    {
        // Validations

        // Call Repository
        _repository.ModifyStudy(oldStudy, newStudy);
    }

    // TOPICS METHOD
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
        // Validations

        // Call Repository
        _repository.ModifyTopic(study, oldtopic, newtopic);
    }

}