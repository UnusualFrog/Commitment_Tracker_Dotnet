using CommitmentsTracker.Core.Data;
using CommitmentsTracker.Core.Models;
using Microsoft.Data.Sqlite;

namespace CommitmentsTracker.Core.Data;

public class CommitmentRepository(string connectionString) : ICommitmentRepository
{   
    // connection string set by primary constructor
    private readonly string _connectionString = connectionString;

    // Get all commitments as a list
    public async Task<List<Commitment>> GetAllAsync(CancellationToken cancellationToken)
    {

        List<Commitment> commitments = [];

        // Create temporary variable for connection to DB
        using var connection = new SqliteConnection(_connectionString);

        // Open connection to DB
        await connection.OpenAsync(cancellationToken);

        // Create a command to be sent by to the DB
        var command = connection.CreateCommand();
        command.CommandText = "Select * FROM commitments";

        // Execute command using temp reader variable to iterate results
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {   
            // Create new commitment from current record and add to list of commitments
            commitments.Add(new Commitment
            {
                ID = reader.GetInt32(0),
                Title = reader.GetString(1),
                Status = reader.GetString(2),
                DueDate = reader.GetDateTime(3),
                OwnerID = reader.GetInt32(4),
            });
        }

        return commitments;
    }

    public async Task<Commitment?> GetByIDAsync(int ID, CancellationToken cancellationToken)
    {
        
        return new Commitment();
    }
    
    public async Task AddAsync( Commitment newCommitment, CancellationToken cancellationToken)
    {
        

    }
}