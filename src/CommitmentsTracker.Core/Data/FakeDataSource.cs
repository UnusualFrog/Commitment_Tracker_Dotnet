using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public class FakeDataSource: IDataSource
{
    public async Task<List<Commitment>> LoadAsync(CancellationToken cancellationToken)
    {
        // Generate random delay to simulate network traffic
        Random rnd = new();
        int delay = rnd.Next(0,11);
        Console.WriteLine($"Random Delay: {delay}s");

        await Task.Delay(
            TimeSpan.FromSeconds(delay), cancellationToken
        );

        return
        [
            new Commitment
            {
                ID = 101,
                Title = "Fake Data Creation",
                Status = "In Progress",
                DueDate = DateTime.Parse("2030-10-11"),
                OwnerID = 1,
                Priority = "High"
            }
        ];
    }
}