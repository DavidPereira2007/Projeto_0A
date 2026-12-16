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
        List<Study> studies = _repository.GetAllStudies();
        if (studies != null) // Valida se lista existe
        {
            Study? studyname = studies.Find(e => e.Name == study.Name);

            if (studyname == null) // Valida se existe um study com esse nome
            {
                // Não existe um study com esse nome
                // Call Repository
                _repository.CreateStudy(study);
            }
        }
        
        
    }

    public List<Study> GetStudies()
    {
        return _repository.GetAllStudies();
    }

    public Study? GetStudy(string StudyName)
    {
        return _repository.GetStudy(StudyName);
    }

    public void Delete_Study(Study study)
    {
        List<Study> studies = _repository.GetAllStudies();
        if (studies != null) // Valida se lista existe
        {
            Study? studyname = studies.Find(e => e.Name == study.Name);

            if (studyname != null) // Valida se existe um study com esse nome
            {
                // existe, pode deletar
                // Call Repository
                _repository.DeleteStudy(studyname);
            }
        }


        
    }

    public void Modify_Study(Study oldStudy, Study newStudy)
    {
        List<Study> studies = _repository.GetAllStudies();
        if (studies != null) // Valida se lista existe
        {
            Study? studyname = studies.Find(e => e.Name == oldStudy.Name);

            if (studyname != null) // Valida se existe um study com esse nome
            {
                // existe, pode modificar
                // Call Repository
                Console.WriteLine(newStudy.Description);
                 _repository.ModifyStudy(studyname, newStudy);
            }
        }
       
    }

}