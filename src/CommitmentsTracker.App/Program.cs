using System.Dynamic;
using CommitmentsTracker.Core.Data;
using CommitmentsTracker.Core.Models;
using CommitmentsTracker.Core.Services;

async static Task GetAllSQL()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get all commitments in a list
    List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

    // Loop through each retrieved commitment and log its title
    for (int i = 0; i <= commitments.Count - 1; i++)
    {
        Console.WriteLine($"Record {i}: " + commitments[i].Title);
    }
}

async static Task GetByIDSQL(int ID)
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get commitment by ID
    Commitment commitment = await repository.GetByIDAsync(ID, CancellationToken.None);

    if (commitment != null)
    {
        Console.WriteLine($"Record Retrieved at ID {ID}: " + commitment.Title);
    }

}

async static Task AddNewRecordSQL(string newTitle, string newStatus, string newDueDate, string newOwnerID, string newPriority)
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    try
    {
        if (string.IsNullOrEmpty(newTitle) || string.IsNullOrEmpty(newStatus) || string.IsNullOrEmpty(newDueDate) || string.IsNullOrEmpty(newOwnerID) || string.IsNullOrEmpty(newPriority))
        {
            throw new InvalidCommitment();
        }

        DateTime result;
        if (!DateTime.TryParse(newDueDate, out result))
        {
            throw new InvalidCommitment();
        }

        await repository.AddAsync(
            new Commitment()
            {
                Title = newTitle,
                Status = newStatus,
                DueDate = DateTime.Parse(newDueDate),
                OwnerID = int.Parse(newOwnerID),
                Priority = newPriority
            },
            CancellationToken.None);
    }
    catch (InvalidCommitment)
    {
        Console.WriteLine("Error: Invalid data entered for new commitment");
    }

}

async static Task ReadJson()
{
    string filepath = "../CommitmentsTracker.Core/Data/data.json";
    FileDataSource file = new(filepath);
    List<Commitment> result = await file.LoadAsync(CancellationToken.None);

    foreach (Commitment commitment in result)
    {
        Console.WriteLine(commitment.Title);
    }
}

async static Task ReadFakeData()
{
    FakeDataSource ds = new();
    List<Commitment> fake_data = await ds.LoadAsync(CancellationToken.None);
    Console.WriteLine(fake_data[0].Title);
}


async static Task GetAllData()
{
    CancellationTokenSource cancel = new();

    string connection_string =
        "Data Source=../../CommitmentsTracker.db";
    string filepath = "../CommitmentsTracker.Core/Data/data.json";

    // Create data source objects
    ICommitmentRepository repository = new CommitmentRepository(connection_string);
    FileDataSource file = new(filepath);
    FakeDataSource ds = new();

    // Create tasks 
    Task t1 = Task.Run(() => repository.GetAllAsync(cancel.Token));
    Task t2 = Task.Run(() => file.LoadAsync(cancel.Token));
    Task t3 = Task.Run(() => ds.LoadAsync(cancel.Token));

    Task t = Task.WhenAll(t1, t2, t3);

    // Run tasks together
    try
    {
        cancel.CancelAfter(5000);
        t.Wait();
    }
    catch
    {
        if (t.Status == TaskStatus.RanToCompletion)
        {
            Console.WriteLine("Successfully read all data");
        }
        else
        {
            Console.WriteLine("ERROR: Process timed out");
        }
    }

}

async static Task GetOverDue()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get all commitments in a list
    List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

    CommitmentQueries query = new();

    CommitmentQueries.GetOverDueItems(commitments);

}

async static Task GetGrouped()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get all commitments in a list
    List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

    CommitmentQueries query = new();

    CommitmentQueries.GetGrouped(commitments);

}

async static Task SortDate()
{
    string connection_string =
        "Data Source=../../CommitmentsTracker.db";

    // Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
    ICommitmentRepository repository = new CommitmentRepository(connection_string);

    // Get all commitments in a list
    List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

    CommitmentQueries query = new();

    CommitmentQueries.SortDueDate(commitments);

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
    Console.WriteLine("4. Load from JSON data");
    Console.WriteLine("5. Load from fake data");
    Console.WriteLine("6. Get all Data");
    Console.WriteLine("7. Get overdue commitments");
    Console.WriteLine("8. Get commitments by owner");
    Console.WriteLine("9. Sort commitments by due date");
    Console.WriteLine("");
    Console.WriteLine("Please enter a selection between 0-10: ");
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
                await GetAllSQL();
                break;
            case 2:
                int user_id = 0;
                while (user_id != -1)
                {
                    Console.WriteLine("Enter an ID to search: ");
                    if (int.TryParse(Console.ReadLine(), out user_id))
                    {
                        Console.WriteLine("Searching for commitment with ID: " + user_id + "...");
                        await GetByIDSQL(user_id);
                        user_id = -1;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please enter a valid integer");
                    }
                }
                break;
            case 3:
                Console.WriteLine("Creating a new commitment...");
                Console.WriteLine("Enter a title: ");
                string newTitle = Console.ReadLine();
                Console.WriteLine("Enter a status: ");
                string newStatus = Console.ReadLine();
                Console.WriteLine("Enter a due date: ");
                string newDueDate = Console.ReadLine();
                Console.WriteLine("Enter an owner ID: ");
                string newOwnerID = Console.ReadLine();
                Console.WriteLine("Enter an priority: ");
                string newPriority = Console.ReadLine();

                await AddNewRecordSQL(newTitle, newStatus, newDueDate, newOwnerID, newPriority);
                break;
            case 4:
                Console.WriteLine("Reading from JSON...");
                await ReadJson();
                break;
            case 5:
                Console.WriteLine("Reading fake data...");
                await ReadFakeData();
                break;
            case 6:
                Console.WriteLine("Doing all tasks...");
                await GetAllData();
                break;
            case 7:
                Console.WriteLine("Getting Overdue Items...");
                await GetOverDue();
                break;
            case 8:
                Console.WriteLine("Getting grouped commitments...");
                await GetGrouped();
                break;
            case 9:
                Console.WriteLine("Sorting  commitments...");
                await SortDate();
                break;
        }

    }
    else
    {
        Console.WriteLine("Invalid Entry, please choose a number between 0-3");
    }
}