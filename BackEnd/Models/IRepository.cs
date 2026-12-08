public interface IRepository<T>
{
    void SaveData(T data);
    T? LoadData();
}