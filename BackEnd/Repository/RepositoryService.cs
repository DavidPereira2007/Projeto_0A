public class RepositoryService
{
    private readonly IRepository<User> _repository;
    public RepositoryService(IRepository<User> repository)
    {
        _repository = repository;
    }   

    // Methods
    
}