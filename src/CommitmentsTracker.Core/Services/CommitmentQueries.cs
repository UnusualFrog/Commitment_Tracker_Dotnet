using CommitmentsTracker.Core.Models;

namespace CommitmentsTracker.Core.Services;


public class CommitmentQueries
{
    public static void GetOverDueItems(List<Commitment> items)
    {
        IEnumerable<Commitment> overdueItems =
            from item in items
            where item.IsOverDue()
            select item; 

        foreach (Commitment item in overdueItems)
        {
            Console.WriteLine($"{item.Title} was overdue on {item.DueDate}");
        }
    }

    public static void GetGrouped(List<Commitment> items)
    {
        var groupedItems =
            from item in items
            group item by item.OwnerID into g
            select new
            {
                ID = g.Key,
                Count = g.Count(),

            };

        foreach (var group in groupedItems)
        {
            Console.WriteLine($"{group.ID} has {group.Count} items");
        }
    }

    public static void SortDueDate(List<Commitment> items)
    {
        IEnumerable<Commitment> sorted =
        from item in items
        orderby item.DueDate
        select item;

        foreach (Commitment item in sorted)
        {
            Console.WriteLine($"{item.Title} has due date of {item.DueDate}");
        }
    }
} 