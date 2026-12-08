using HandlerJson;
public class RepositoryService
{
    private readonly string _filePath;

    public RepositoryService(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveData<T>(T data)
    {
        JsonService.Save(_filePath, data);
    }

    public T? LoadData<T>()
    {
        return JsonService.Read<T>(_filePath);
    }
}