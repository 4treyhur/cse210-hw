// EXCEEDING REQUIREMENTS
// 1. Leveling system: every 1000 points the player levels up and earns a new
//    title (from "Novice Quester" to "Eternal Legend"). The current level and
//    the points needed for the next level are shown with the score, and a
//    "LEVEL UP!" message appears when a new level is reached.
// 2. Negative goals: a fourth kind of goal (NegativeGoal) for bad habits.
//    Each time it is recorded the player loses points (the score never goes
//    below zero). The saving and loading also supports this new type.
// 3. Recording a goal that is already complete (a simple or checklist goal)
//    gives no extra points and tells the user so.
// 4. Input validation and error handling: numbers are validated, and loading
//    a missing or damaged file shows a message and keeps the current goals.
class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();
        goalManager.Start();
    }
}
