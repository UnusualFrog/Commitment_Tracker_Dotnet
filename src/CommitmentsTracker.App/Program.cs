using CommitmentsTracker.Core.Data;
using CommitmentsTracker.Core.Models;


async static void GetAll()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get all commitments in a list
    List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

    // Loop through each retrieved commitment and log its title
    for (int i = 0; i <= commitments.Count -1; i++)
    {
        Console.WriteLine($"Record {i}: " + commitments[i].Title);
    }
}

async static void GetByID(int ID)
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get commitment by ID
    Commitment commitment = await repository.GetByIDAsync(ID, CancellationToken.None);

    // Loop through each retrieved commitment and log its title
    Console.WriteLine($"Record Retrieved at ID {ID}: " + commitment.Title);
}

async static void AddNewRecord()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";
}

// Verifying running directory
Console.WriteLine(
    $"Working directory: {Directory.GetCurrentDirectory()}");

int userInput = 0;
while (userInput != -1)
{
    Console.WriteLine("========== Commitment Tracker .NET ==========");
    Console.WriteLine("0. Exit");
    Console.WriteLine("1. Get All Commitments");
    Console.WriteLine("2. Get Commitment by ID");
    Console.WriteLine("3. Add New Commitments");
    Console.WriteLine("");
    Console.WriteLine("Please enter a selection between 0-3: ");
    if (int.TryParse(Console.ReadLine(), out userInput))
    {
        Console.WriteLine("You Chose " + userInput);

        switch (userInput)
        {
            case 0:
                Console.WriteLine("Exiting...");
                userInput = -1;
                break;
            case 1:
                Console.WriteLine("Reading all records...");
                GetAll();
                break;
            case 2:
                int user_id = 0;
                while (user_id != -1)
                {
                    Console.WriteLine("Enter an ID to search: ");
                    if (int.TryParse(Console.ReadLine(), out user_id))
                    {
                        Console.WriteLine("Searching for commitment with ID: " + user_id + "...");
                        GetByID(user_id);
                        user_id = -1;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please enter a valid integer");
                    }
                }
                break;
            case 3:
                AddNewRecord();
                break;
        }

    }
    else
    {
        Console.WriteLine("Invalid Entry, please choose a number between 0-3");
    }
}