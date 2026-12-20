
using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public interface ICommitmentRepository
{
    Task<List<Commitment>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Commitment?> GetByIDAsync(
        int ID,
        CancellationToken cancellationToken);

    Task AddAsync(
        Commitment commitment,
        CancellationToken cancellationToken
    );
}