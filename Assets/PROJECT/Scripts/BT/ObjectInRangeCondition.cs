using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "ObjectInRange", story: "Any [Object] is within [x] range of [Target]", category: "Conditions", id: "cc74c81ecc0c5f4c9c05aa92487725bc")]
public partial class ObjectInRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> Object;
    [SerializeReference] public BlackboardVariable<float> X;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue()
    {
        if(Object.Value == null || Target.Value == null)
            return false;

        foreach(GameObject obj in Object.Value)
        {
            if(Vector3.Distance(obj.transform.position, Target.Value.transform.position) <= X.Value)
            {
                return true;
            }
        }

        return false;
    }
    
    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
