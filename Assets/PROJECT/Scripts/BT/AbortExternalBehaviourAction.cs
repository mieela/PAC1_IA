using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AbortExternalBehaviour", story: "[Object] sets external behaviours overriden [Overriden]", category: "Action", id: "06bc5fb6f8c1fe5070eb45905ff3588e")]
public partial class AbortExternalBehaviourAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;
    [SerializeReference] public BlackboardVariable<bool> Overriden;

    FlockMember fMember;

    protected override Status OnStart()
    {
        fMember = Object.Value.GetComponent<FlockMember>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {

        return Status.Success;
    }

    protected override void OnEnd()
    {
        fMember.SetExternalControl(Overriden.Value);
    }
}

