public class Study
{
    public Guid Id { get; private set; } = Guid.NewGuid(); // Já gera um ID único na hora de sua criação
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StudyTime { get; set; }
    public List<Topic> TopicList { get; set;} = new List<Topic>();
}