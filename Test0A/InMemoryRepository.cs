namespace Test0A;

internal sealed class InMemoryRepository<T> : IRepository<T>
{
    private T? _data;

    public void SaveData(T data)
    {
        _data = data;
    }

    public T? LoadData()
    {
        return _data;
    }
}
