using System.Buffers;
using System.Net;

namespace CommitmentsTracker.Core.Models;

public class Commitment
{
    public int ID {get;set;}
    public string Title {get;set;} = String.Empty;
    public string Status {get;set;} = String.Empty;
    public DateTime DueDate {get;set;}
    public int OwnerID {get;set;}

    public string Priority {get;set;} = String.Empty;

    public bool IsOverDue()
    {
        return DueDate < DateTime.Now && Status != "Completed";
    }

}
