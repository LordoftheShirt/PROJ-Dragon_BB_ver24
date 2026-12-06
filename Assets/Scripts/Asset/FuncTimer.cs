using System;
using UnityEngine;

//simple class which times and logs methods in the editor
public class FuncTimer
{
    public static void TimeAction(Action action)
    {
        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();

        action();

        stopwatch.Stop();
        Debug.Log("Time taken to complete <color=yellow><b>" + action.Method.Name + "()</b></color> :  <color=green>" + (stopwatch.Elapsed) + " </color>");
        stopwatch.Reset();
    }

    //for methods with one parameter, where the argument can be any type
    public static void TimeAction<T>(Action<T> action, T arg)
    {
        System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
        stopwatch.Start();

        action(arg);

        stopwatch.Stop();
        Debug.Log("Time taken to complete <color=yellow><b>" + action.Method.Name + "()</b></color> :  <color=green>" + (stopwatch.Elapsed) + " </color>");
        stopwatch.Reset();
    }

}
