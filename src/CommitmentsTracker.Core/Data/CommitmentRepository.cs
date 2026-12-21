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
                Priority = reader.GetString(5)
            });
        }

        return commitments;
    }

    // Get commitment by ID
    public async Task<Commitment?> GetByIDAsync(int ID, CancellationToken cancellationToken)
    {
        // Open DB connection
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        // Create command with paramaterizer query
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM commitments WHERE id = $id";
        command.Parameters.AddWithValue("$id", ID);

        // Execute Command
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        // Read results and assign to new commitment
        await reader.ReadAsync(cancellationToken);
        Commitment found_commitment = new()
        {
            ID = reader.GetInt32(0),
            Title = reader.GetString(1),
            Status = reader.GetString(2),
            DueDate = reader.GetDateTime(3),
            OwnerID = reader.GetInt32(4),
            Priority = reader.GetString(5)
        };

        return found_commitment;
    }
    
    // Add new commitment
    public async Task AddAsync( Commitment newCommitment, CancellationToken cancellationToken)
    {
        // Open connection
        using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO commitments (title, status, dueDate, ownerID, priority) VALUES ($title, $status, $dueDate, $ownerID, $priority)";
        command.Parameters.AddWithValue("$title", newCommitment.Title);
        command.Parameters.AddWithValue("$status", newCommitment.Status);
        command.Parameters.AddWithValue("$dueDate", newCommitment.DueDate);
        command.Parameters.AddWithValue("$ownerID", newCommitment.OwnerID);
        command.Parameters.AddWithValue("$priority", newCommitment.Priority);


        using var reader = await command.ExecuteReaderAsync(cancellationToken);
    }
}