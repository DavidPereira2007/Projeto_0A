using System.CommandLine;
using BackEnd.Services;

namespace CLI.Commands;

public static class DeleteTopic
{
    private static readonly Argument<string> StudyNameArgument = new("studyname")
    {
        Description = "Name of the study"
    };

    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = "Name of topic"
    };

    public static Command Create(StudyService studyService, TopicService topicService)
    {
        var command = new Command("topicdel", "Delete a topic")
        {
            Arguments = { StudyNameArgument, NameArgument }
        };

        command.SetAction(parseResult =>
        {
            var studyName = parseResult.GetValue(StudyNameArgument)!;
            var topicName = parseResult.GetValue(NameArgument)!;

            var study = studyService.GetStudy(studyName);
            if (study == null)
            {
                Console.WriteLine($"Study: {studyName} not found");
                return 0;
            }

            var topic = topicService.GetTopic(study, topicName);
            if (topic == null)
            {
                Console.WriteLine($"Topic: {topicName} not found");
                return 0;
            }

            topicService.Delete_Topic(study, topic);
            Console.WriteLine($"{topicName}, Deleted");
            return 0;
        });

        return command;
    }
}
