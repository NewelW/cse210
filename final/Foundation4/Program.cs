using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = [];
        RunningActivity runningActivity = new RunningActivity("12/8/26", 30, 2.2);
        activities.Add(runningActivity);
        CyclingActivity cyclingActivity = new CyclingActivity("12/8/26", 30, 15);
        activities.Add(cyclingActivity);
        SwimmingActivity swimmingActivity = new SwimmingActivity("12/8/26", 30, 70);
        activities.Add(swimmingActivity);

        Console.WriteLine("Fitness Center Tracking:");
        foreach (Activity activity in activities)
        {
            activity.GetSummary();
        }
    }
}