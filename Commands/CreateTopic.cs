using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class CreateTopic
{
    private static readonly Argument<string> StudyNameArgument = new("studyname")
    {
        Description = "Name of the study"
    };

    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = "Name of topic"
    };

    private static readonly Argument<string> DescriptionArgument = new("description")
    {
        Description = "Description of topic"
    };

    public static Command Create(StudyService studyService, TopicService topicService)
    {
        var command = new Command("topicadd", "Create a new topic")
        {
            Arguments = { StudyNameArgument, NameArgument, DescriptionArgument }
        };

        command.SetAction(parseResult =>
        {
            var studyName = parseResult.GetValue(StudyNameArgument)!;
            var name = parseResult.GetValue(NameArgument)!;
            var description = parseResult.GetValue(DescriptionArgument)!;

            var study = studyService.GetStudy(studyName);
            if (study == null)
            {
                Console.WriteLine($"Study: {studyName} not found");
                return 0;
            }

            var topic = new Topic
            {
                Name = name,
                Description = description
            };

            topicService.Create_Topic(study, topic);
            Console.WriteLine($"{name} Created");
            return 0;
        });

        return command;
    }
}
