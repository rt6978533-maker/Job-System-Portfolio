using UnityEngine;

[CreateAssetMenu(fileName = "JobConfig", menuName = "JobSystem/JobConfig", order = 0)]
public class JobData : ScriptableObject
{
    public int CountObjectCreated = 100;
    public float LifeTime = 10.0f;
    public float Speed = 2.0f;
}
