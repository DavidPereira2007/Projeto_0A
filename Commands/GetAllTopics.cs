using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class GetAllTopics
{
    private static readonly Argument<string> StudyNameArgument = new("studyname")
    {
        Description = "Name of the study"
    };

    public static Command Create(StudyService studyService, TopicService topicService)
    {
        var command = new Command("topiclist", "Get all topics")
        {
            Arguments = { StudyNameArgument }
        };

        command.SetAction(parseResult =>
        {
            var studyName = parseResult.GetValue(StudyNameArgument)!;
            var study = studyService.GetStudy(studyName);
            if (study == null)
            {
                Console.WriteLine($"Study: {studyName} not found");
                return 0;
            }

            List<Topic> topics = topicService.GetTopics(study);

            foreach (Topic topic in topics)
            {
                Console.WriteLine($"Name: {topic.Name}");
                Console.WriteLine($"Description: {topic.Description}");
                Console.WriteLine($"StudyTime: {topic.StudyTime}");
                Console.WriteLine($"Topic ID: {topic.Id}");
                Console.WriteLine();
            }

            return 0;
        });

        return command;
    }
}
