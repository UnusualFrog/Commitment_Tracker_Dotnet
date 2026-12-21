using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public class FakeDataSource: IDataSource
{
    public async Task<List<Commitment>> LoadAsync(CancellationToken cancellationToken)
    {

        await Task.Delay(
            TimeSpan.FromSeconds(2), cancellationToken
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