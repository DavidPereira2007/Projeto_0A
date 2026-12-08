public class Study
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StudyTime { get; set; }
    public List<Topic> TopicList { get; set;} = new List<Topic>();
}