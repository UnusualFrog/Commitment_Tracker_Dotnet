using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public interface IDataSource
{
    Task<List<Commitment>> LoadAsync(CancellationToken cancellationToken);    
}