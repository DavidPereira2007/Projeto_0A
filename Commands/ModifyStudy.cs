using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class ModifyStudy
{

    // Arguments
    private static readonly Argument<string> StudynameArgument = new("Studyname")
    {
        Description = "name of the study that will be modified "
    };

    private static readonly Argument<string> NameArgument = new("name")
    {
        Description = " new Name of study"
    };

    private static readonly Argument<string> DescriptionArgument = new("description")
    {
        Description = "new description of study"
    };

    // Construct command
    public static Command Create(StudyService studyService)
    {
        var command = new Command("studyedit", "Modify the Study, write default so as not to change the value")
        {
          Arguments = {StudynameArgument, NameArgument, DescriptionArgument}  
        };

        // Action command
        command.SetAction(parseResult =>
        {
            var description = parseResult.GetValue(DescriptionArgument)!;
            var name = parseResult.GetValue(NameArgument)!;
            var Studyname = parseResult.GetValue(StudynameArgument)!;

            var study = new Study
            {
            Name = name,
            Description = description
            };

            Study? OldStudy = studyService.GetStudy(Studyname);
            if (OldStudy != null)
            {
                studyService.Modify_Study(OldStudy, study);
                Console.WriteLine($"{Studyname} modified for Name: {name} and Description: {description}");
            }

            return 0; 
        });
        
        return command;
    }

}