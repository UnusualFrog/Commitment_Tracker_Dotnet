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
        // Read raw JSON
        string json = await File.ReadAllTextAsync(_filepath, cancellationToken);

        var options = new JsonSerializerOptions
        {
          PropertyNameCaseInsensitive = true  
        };
        
        Console.WriteLine(json);

        // Convert JSON data to objects
        return JsonSerializer.Deserialize<List<Commitment>>(json, options) ?? [];
    }
}