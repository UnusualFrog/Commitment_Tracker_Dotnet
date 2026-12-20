using CommitmentsTracker.Core.Data;
using CommitmentsTracker.Core.Models;

Console.WriteLine("Welcome to Commitment Tracker!");

// Verifying running directory
Console.WriteLine(
    $"Working directory: {Directory.GetCurrentDirectory()}");

string connection_string =
    "Data Source=../../CommitmentsTracker.db";


// Create an instance of the repository for retrieving data, type defined as interface for easy switching of implementations
ICommitmentRepository repository = new CommitmentRepository(connection_string);

// Get all commitments in a list
List<Commitment> commitments = await repository.GetAllAsync(CancellationToken.None);

// Loop through each retrieved commitment and log its title
foreach (var commitment in commitments)
{
    Console.WriteLine(commitment.Title);
}

Commitment result = await repository.GetByIDAsync(2, CancellationToken.None);
Console.WriteLine(result.Title);

await repository.AddAsync(new(){
    Title = "Make lots of Money",
    Status = "In Progress",
    DueDate = new DateTime(2027, 01, 01),
    OwnerID = 3
}, CancellationToken.None);
