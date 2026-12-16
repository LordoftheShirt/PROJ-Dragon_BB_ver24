using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlueprintTracker : MonoBehaviour
{
    public static Action<Blueprint> OnAddBlueprint { get; set; }
    public static Action<Blueprint> OnRemoveBlueprint { get; set; }

    private static readonly HashSet<Blueprint> _trackedBlueprints = new();

    public static void AddBlueprint(Blueprint blueprint)
    {
        if (blueprint == null) return;

        if (_trackedBlueprints.Add(blueprint))
        {
            TaskEventBus.Publish(TaskEventType.RecipePinned);
            OnAddBlueprint?.Invoke(blueprint);
        }
    }

    public static void RemoveBlueprint(Blueprint blueprint)
    {
        if (blueprint == null) return;

        if (_trackedBlueprints.Remove(blueprint))
        {
            OnRemoveBlueprint?.Invoke(blueprint);
        }
    }

    public static bool IsTracking(Blueprint blueprint) => _trackedBlueprints.Contains(blueprint);

    [SerializeField] private BlueprintTrackerInstance template;
    private Dictionary<Blueprint, BlueprintTrackerInstance> _instances = new();

    private void Start()
    {
        template.gameObject.SetActive(false);

        foreach (Blueprint blueprint in _trackedBlueprints)
        {
            CreateUI(blueprint);
        }

        OnAddBlueprint += CreateUI;
        OnRemoveBlueprint += RemoveUI;
    }

    private void CreateUI(Blueprint blueprint)
    {
        BlueprintTrackerInstance instance = Instantiate(template, template.transform.parent);
        instance.gameObject.SetActive(true);

        instance.Setup(blueprint);

        _instances[blueprint] = instance;

        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
    }

    private void RemoveUI(Blueprint blueprint)
    {
        if (!_instances.TryGetValue(blueprint, out BlueprintTrackerInstance instance))
        {
            return;
        }

        Destroy(instance.gameObject);
        _instances.Remove(blueprint);
    }
}
