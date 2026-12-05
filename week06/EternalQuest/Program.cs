//Darwin J. Tovar.
//Eternal Quest for BYU pathway.
// Description: Entry point that initializes and starts the Eternal Quest application.
//have 5 class in this project: Goal, SimpleGoal, EternalGoal, ChecklistGoal, GoalManager.
// 1. Goal
// Description: Abstract base class representing a general goal with shared
// attributes (_shortName, _description, _points) and polymorphic methods
// for recording events, checking completion, formatting details, and saving.
// 2. SimpleGoal
// Description: Derived from Goal. Represents a one-time goal that can be
// marked complete once recorded and awards its assigned points.
// 3. EternalGoal
// Description: Derived from Goal. Represents an ongoing goal that never marks
// as complete and awards points every time an event is recorded.
// 4. ChecklistGoal
// Description: Derived from Goal. Represents a goal that must be accomplished a
// target number of times, awarding points per completion and a bonus upon finishing.
// 5. GoalManager
// Description: Manages the interactive menu, list of goals, player score,
// leveling progression, event recording, and saving/loading goals from a file.
// Creativity for this project includes a dynamic leveling system (1 level per 1,000 points) with progress
// toward the next level displayed alongside the score and a "Level Up!" alert:
// whenever a new level threshold is reached after recording an event.

using System;



class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}