// <summary>
// RepositoryService.cs
// Todo o gerenciamento de dados é feito aqui, ele é responsável por criar, deletar, modificar e pegar os dados do usuário.
// suas funções estão sincronas apenas, para uma melhor performance e para não travar a aplicação, futuramente será implementado funções assincronas.
// </summary>

namespace BackEnd.Repository;

public class RepositoryService
{
    private readonly IRepository<User> _repository;
    public RepositoryService(IRepository<User> repository)
    {
        _repository = repository;
    }

    // Methods
    

    // STUDY METHODS
    public void CreateStudy(Study study)
    {
        var user = _repository.LoadData() ?? new User(); // Load existing user data or create a new user if none exists
        user.StudyList.Add(study); // Add the new study to the user's study list
        _repository.SaveData(user); // Save the updated user data back to the repository
    }

    public void DeleteStudy(Study study)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            user.StudyList.RemoveAll(existingStudy => existingStudy.Id == study.Id);
            _repository.SaveData(user); // Save the updated user data back to the repository
        }
    }

    public List<Study> GetAllStudies()
    {
        var user = _repository.LoadData();
        return user?.StudyList ?? new List<Study>(); // Return the user's study list or an empty list if no user data exists
    }

    public Study? GetStudy(string Studyname)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            Study? existingStudy = user.StudyList.FirstOrDefault(existingStudy => existingStudy.Name == Studyname);
            if (existingStudy != null)
            {
                return existingStudy;
            }
        }

        return null;
        
    }

    public Topic? GetTopic(Study study,string TopicName)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            Study? existingStudy = user.StudyList.FirstOrDefault(existingStudy => existingStudy.Name == study.Name);
            if (existingStudy != null)
            {
                Topic? existingTopic = existingStudy.TopicList.FirstOrDefault(existingTopic => existingTopic.Name == TopicName);
                if (existingTopic != null)
                {
                    return existingTopic;
                }
            }
        }

        return null;
        
    }

    /*
    Tive um problema para identificar um problema ao modificar um study, a maior dificuldade foi justamente achar esse problema
    o que já me fez perceber que preciso aprender a usar Logs,Debugger, entre outros para ir além de apenas Console.Write
    o que provavelmente teria me ajudado a achar o problema de forma mais rapida 

    Ao identificar o problema pude resolver ele de forma bem simples, então nesse caso identificar ele foi mais dificil do que resolver
    
    */
    public Study? ModifyStudy(Study oldStudy, Study newStudy)
    {
        var user = _repository.LoadData();
        if (user == null)
        {
            return null;
        }

        // Busca pelo ID, garantindo que funcione mesmo com instâncias diferentes na memória
        int index = user.StudyList.FindIndex(s => s.Id == oldStudy.Id);
        Console.WriteLine(oldStudy.Id);
        
        if (index != -1)
        {
            //newStudy.Id = oldStudy.Id; 

            user.StudyList[index] = newStudy;
            _repository.SaveData(user);

            Console.WriteLine($"Study: {user.StudyList[index].Description}");
            return newStudy;
        }

        return null;
    }


    // TOPICS METHODS
    public void CreateTopic(Study study, Topic topic)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            var existingStudy = user.StudyList.FirstOrDefault(existingStudy =>
                existingStudy.Id == study.Id || existingStudy.Name == study.Name);
            if (existingStudy != null)
            {
                existingStudy.TopicList.Add(topic); // Add the new topic to the specified study's topic list
                _repository.SaveData(user); // Save the updated user data back to the repository
            }
        }
    }

    public void DeleteTopic(Study study, Topic topic)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            var existingStudy = user.StudyList.FirstOrDefault(existingStudy =>
                existingStudy.Id == study.Id || existingStudy.Name == study.Name);
            if (existingStudy != null)
            {
                existingStudy.TopicList.RemoveAll(existingTopic =>
                    existingTopic.Id == topic.Id || existingTopic.Name == topic.Name);
                _repository.SaveData(user); // Save the updated user data back to the repository
            }
        }
    }

    public List<Topic> GetAllTopics(Study study)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            var existingStudy = user.StudyList.FirstOrDefault(existingStudy =>
                existingStudy.Id == study.Id || existingStudy.Name == study.Name);
            if (existingStudy != null)
            {
                return existingStudy.TopicList; // Return the topic list of the specified study
            }
        }
        return new List<Topic>(); // Return an empty list if the study was not found or user data does not exist
    }

    public Topic? ModifyTopic(Study study, Topic oldTopic, Topic newTopic)
    {
        var user = _repository.LoadData();
        if (user != null)
        {
            var existingStudy = user.StudyList.FirstOrDefault(existingStudy =>
                existingStudy.Id == study.Id || existingStudy.Name == study.Name);
            if (existingStudy != null)
            {
                int index = existingStudy.TopicList.FindIndex(existingTopic =>
                    existingTopic.Id == oldTopic.Id || existingTopic.Name == oldTopic.Name);
                if (index != -1)
                {
                    existingStudy.TopicList[index] = newTopic; // Replace the old topic with the new topic in the specified study's topic list
                    _repository.SaveData(user); // Save the updated user data back to the repository
                    return newTopic; // Return the modified topic
                }
            }
        }
        return null; // Return null if the old topic was not found or user data does not exist
    }
}