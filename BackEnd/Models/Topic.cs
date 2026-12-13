// o ideal aqui é proteger os sets e criar methodos para gerar o name e description,
//  garantindo assim que a classe não seja criada com tais vazios ou grandes demais

public class Topic
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StudyTime { get; private set; } = DateTime.UtcNow;
}