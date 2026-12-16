using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class ModifyTopic
{
    private static readonly Argument<string> StudyNameArgument = new("studyname")
    {
        Description = "Name of the study"
    };

    private static readonly Argument<string> TopicNameArgument = new("Topicname")
    {
        Description = "Name of the topic that will be modified"
    };

    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = "New name of topic"
    };

    private static readonly Argument<string> DescriptionArgument = new("description")
    {
        Description = "New description of topic"
    };

    public static Command Create(StudyService studyService, TopicService topicService)
    {
        var command = new Command("topicedit", "Modify the topic")
        {
            Arguments = { StudyNameArgument, TopicNameArgument, NameArgument, DescriptionArgument }
        };

        command.SetAction(parseResult =>
        {
            var studyName = parseResult.GetValue(StudyNameArgument)!;
            var topicName = parseResult.GetValue(TopicNameArgument)!;
            var name = parseResult.GetValue(NameArgument)!;
            var description = parseResult.GetValue(DescriptionArgument)!;

            var study = studyService.GetStudy(studyName);
            if (study == null)
            {
                Console.WriteLine($"Study: {studyName} not found");
                return 0;
            }

            var oldTopic = topicService.GetTopic(study, topicName);
            if (oldTopic == null)
            {
                Console.WriteLine($"Topic: {topicName} not found");
                return 0;
            }

            var newTopic = new Topic
            {
                Name = name,
                Description = description
            };

            topicService.Modify_Topic(study, oldTopic, newTopic);
            Console.WriteLine($"{topicName} modified for Name: {name} and Description: {description}");
            return 0;
        });

        return command;
    }
}
