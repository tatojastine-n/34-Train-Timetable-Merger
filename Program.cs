using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class TrainService
{
    public string Name { get; set; }
    public DateTime Arrival { get; set; }
    public DateTime Departure { get; set; }
    public int? Platform { get; set; } = null;

    public TrainService(string name, DateTime arrival, DateTime departure)
    {
        Name = name;
        Arrival = arrival;
        Departure = departure;
    }
}

public class ScheduleMerger
{
    private readonly int _turnaroundMinutes;
    private readonly int _platformCount;

    public ScheduleMerger(int turnaroundMinutes, int platformCount)
    {
        _turnaroundMinutes = turnaroundMinutes;
        _platformCount = platformCount;
    }

    public List<TrainService> MergeSchedules(List<TrainService> schedule1, List<TrainService> schedule2)
    {
        var merged = new List<TrainService>();
        merged.AddRange(schedule1);
        merged.AddRange(schedule2);
        merged = merged.OrderBy(s => s.Arrival).ToList();

        var platformAvailability = new Dictionary<int, DateTime>();
        var conflicts = new List<TrainService>();

        for (int i = 1; i <= _platformCount; i++)
        {
            platformAvailability[i] = DateTime.MinValue;
        }

        foreach (var service in merged)
        {
            var selectedPlatform = -1;
            var earliestAvailable = DateTime.MaxValue;

            foreach (var platform in platformAvailability)
            {
                if (platform.Value.AddMinutes(_turnaroundMinutes) <= service.Arrival)
                {
                    selectedPlatform = platform.Key;
                    platformAvailability[platform.Key] = service.Departure;
                    service.Platform = selectedPlatform;
                    break;
                }
                else if (platform.Value < earliestAvailable)
                {
                    earliestAvailable = platform.Value;
                }
            }

            if (selectedPlatform == -1)
            {
                var availableTime = earliestAvailable.AddMinutes(_turnaroundMinutes);
                conflicts.Add(new TrainService(
                    $"{service.Name} (CONFLICT - needs {service.Arrival}, but earliest: {availableTime})",
                    service.Arrival,
                    service.Departure));
            }
        }

        merged.AddRange(conflicts);

        return merged;
    }
}

namespace Train_Timetable_Merger
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var schedule1 = new List<TrainService>
        {
            new TrainService("Service A", DateTime.Today.AddHours(8), DateTime.Today.AddHours(9)),
            new TrainService("Service B", DateTime.Today.AddHours(10), DateTime.Today.AddHours(11))
        };

            var schedule2 = new List<TrainService>
        {
            new TrainService("Service C", DateTime.Today.AddHours(9), DateTime.Today.AddHours(9.5)),
            new TrainService("Service D", DateTime.Today.AddHours(10.5), DateTime.Today.AddHours(11.5))
        };

            // Create merger with 30min turnaround and 2 platforms
            var merger = new ScheduleMerger(turnaroundMinutes: 30, platformCount: 2);
            var mergedSchedule = merger.MergeSchedules(schedule1, schedule2);

            // Display merged schedule
            Console.WriteLine("Merged Schedule:");
            Console.WriteLine("Time\t\tPlatform\tService");

            foreach (var service in mergedSchedule)
            {
                var platformDisplay = service.Platform.HasValue
                    ? $"Platform {service.Platform}"
                    : "NO PLATFORM";

                Console.WriteLine($"{service.Arrival:t}-{service.Departure:t}\t{platformDisplay}\t{service.Name}");
            }

            var conflictCount = mergedSchedule.Count(s => !s.Platform.HasValue);
            if (conflictCount > 0)
            {
                Console.WriteLine($"\n{conflictCount} conflict(s) detected!");
            }
        }
    }
}
