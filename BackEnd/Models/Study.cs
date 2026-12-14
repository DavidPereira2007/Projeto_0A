// o ideal aqui é proteger os sets e criar methodos para gerar o name e description,
//  garantindo assim que a classe não seja criada com tais vazios ou grandes demais

public class Study
{
    public Guid Id { get; private set; } = Guid.NewGuid(); // Já gera um ID único na hora de sua criação
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StudyTime { get; private set; } = DateTime.UtcNow;
    public List<Topic> TopicList { get; set;} = new List<Topic>();
}