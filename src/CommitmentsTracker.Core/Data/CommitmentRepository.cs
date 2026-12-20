using CommitmentsTracker.Core.Data;
using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public class CommitmentRepository: ICommitmentRepository
{
    private readonly string _connectionString;

    public CommitmentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Commitment>> GetAllAsync(CancellationToken cancellationToken)
    {

        return new List<Commitment>();
    }

    public async Task<Commitment?> GetByIDAsync(int ID, CancellationToken cancellationToken)
    {
        
        return new Commitment();
    }
    
    public async Task AddAsync( Commitment newCommitment, CancellationToken cancellationToken)
    {
        

    }
}