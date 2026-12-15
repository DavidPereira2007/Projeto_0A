using System.CommandLine;
using BackEnd.Services;
using BackEnd.Repository;

namespace CLI.Commands;

public static class GetAllStudies
{

    // no Arguments

    // Construct command
    public static Command Create(StudyService studyService)
    {
        var command = new Command("getstudies", "get all studies")
        {
          Arguments = {}  
        };

        // Action command
        command.SetAction(parseResult =>
        {
            List<Study> studies = studyService.GetStudies();

            foreach (Study study in studies)
            {
                Console.WriteLine($"Name: {study.Name}");
                Console.WriteLine($"Description: {study.Description}");
                Console.WriteLine($"StudyTime: {study.StudyTime}");
                Console.WriteLine($"Study ID: {study.Id}");
            }

            return 0; 
        });
        
        return command;
    }

}