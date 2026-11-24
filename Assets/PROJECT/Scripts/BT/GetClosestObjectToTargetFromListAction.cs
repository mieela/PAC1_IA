using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Get closest Object to Target from List", story: "Get closest [Object] to [Target] from [List]", category: "Action", id: "3e6e1e73094f8388fa961fd5afa34197")]
public partial class GetClosestObjectToTargetFromListAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<List<GameObject>> List;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        GameObject closestObject = null;
        float closestDistance = float.MaxValue;

        foreach (GameObject obj in List.Value)
        {
            float distance = Vector3.Distance(Target.Value.transform.position, obj.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestObject = obj;
            }
        }

        Object.Value = closestObject;

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

