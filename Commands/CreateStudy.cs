using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class CreateStudy
{

    // Arguments
    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = "Name of study"
    };

    private static readonly Argument<string> DescriptionArgument = new("description")
    {
        Description = "description of study"
    };

    // Construct command
    public static Command Create(StudyService studyService)
    {
        var command = new Command("studyadd", "Create a new study")
        {
          Arguments = {NameArgument, DescriptionArgument}  
        };

        // Action command
        command.SetAction(parseResult =>
        {
            var description = parseResult.GetValue(DescriptionArgument)!;
            var name = parseResult.GetValue(NameArgument)!;

            var study = new Study
            {
            Name = name,
            Description = description
            };

            studyService.Create_Study(study);

            Console.WriteLine($"{name} Created");
            return 0; 
        });
        
        return command;
    }

}