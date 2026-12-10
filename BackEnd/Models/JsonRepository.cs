using HandlerJson;
public class JsonRepository<T> : IRepository<T>
{
    private readonly string _filePath;

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
    }

    public void SaveData(T data)
    {
        JsonService.Save(_filePath, data);
    }

    public T? LoadData()
    {
        return JsonService.Read<T>(_filePath);
    }
}