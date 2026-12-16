using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class DeleteStudy
{

    // Arguments
    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = "Name of study"
    };

    // Construct command
    public static Command Create(StudyService studyService)
    {
        var command = new Command("studydel", "delete a study")
        {
          Arguments = {NameArgument}  
        };

        // Action command
        command.SetAction(parseResult =>
        {
            var name = parseResult.GetValue(NameArgument)!;

            var study = new Study
            {
            Name = name,
            };

            studyService.Delete_Study(study);
            Console.WriteLine($"{study.Name}, Deleted");

            return 0; 
        });
        
        return command;
    }

}