using System;
using System.Collections.Generic;

// events are added to this dictionary from the TaskData script
public static class TaskEventBus
{
    private static readonly Dictionary<TaskEventType, Action<int>> eventDictionary = new();

    public static void Subscribe(TaskEventType eventType, Action<int> listener)
    {
        if (!eventDictionary.ContainsKey(eventType))
            eventDictionary[eventType] = null;

        eventDictionary[eventType] += listener;
    }

    public static void Unsubscribe(TaskEventType eventType, Action<int> listener)
    {
        if (eventDictionary.ContainsKey(eventType))
            eventDictionary[eventType] -= listener;
    }

    // Call this from ANY existing script when something happens
    public static void Publish(TaskEventType eventType, int amount = 1)
    {
        if (eventDictionary.TryGetValue(eventType, out var action))
            action?.Invoke(amount);
    }
}