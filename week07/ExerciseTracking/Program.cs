//Exwercise tracking program
//For BYU Pathway Wordwide.
//autor: Darwin J Tovar
//in this program i make used the knowledge that adquired in the course CSE210,
//implementing the concepts of abstraction, encapsulation, inheritance, polymorphism to create a program that tracks different types of physical activities.
//the class used in this program are: Activity, Running, StationaryBicycle, Swimming.
// 1. The Activity class is an abstract class that stores shared activity data and builds the summary string.
// 2. The Running class is a derived class for running activities tracking distance in miles.
// 3. The StationaryBicycle class is a derived class for stationary bicycle workouts tracking speed in mph.
// 4. The Swimming class is a derived class for lap swimming where each lap is 50 meters.
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        activities.Add(new Running("03 Nov 2022", 30, 3.0));
        activities.Add(new StationaryBicycle("03 Nov 2022", 30, 6.0));
        activities.Add(new Swimming("03 Nov 2022", 30, 48));

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}