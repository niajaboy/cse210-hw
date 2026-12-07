using System;

/*
Exceeding Core Requirements:
1. Leveling & Rank System: In GoalManager, the player levels up every 500 points 
   and unlocks new titles (such as "Novice Seeker", "Quest Knight", and 
   "Legendary Ninja Unicorn"), with a celebration message whenever they level up.
2. NegativeGoal Class: Added a fourth goal type (NegativeGoal) that inherits from 
   Goal to track bad habits. Recording a negative goal deducts points from the 
   player's score instead of adding them.
*/

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}