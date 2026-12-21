using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Data;

public class FileDataSource(string filepath) : IDataSource
{
    private readonly string _filepath = filepath;
    public async Task<List<Commitment>> LoadAsync(CancellationToken cancellationToken)
    {
        List<Commitment> commitments = [];

        try
        {
            // Read raw JSON
            string json = await File.ReadAllTextAsync(_filepath, cancellationToken);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            commitments = JsonSerializer.Deserialize<List<Commitment>>(json, options) ?? [];
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Failed to read JSON file");
        } catch (Exception)
        {
            Console.WriteLine("Failed to parse JSON file");
        }


        // Convert JSON data to objects
        return commitments;
    }
}