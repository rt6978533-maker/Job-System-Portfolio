using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

public class WaveEffect : Effect
{
    [SerializeField] private JobData _jobData;
    [SerializeField] private GameObject _prefab;

    private NativeArray<Vector3> _dir;
    private TransformAccessArray _transformArray;
    private JobHandle _job;

    private bool _isPlaying = false;

    private void Awake() => Destroy(gameObject, _jobData.LifeTime);

    private void OnDestroy()
    {
        if (_isPlaying == false) return;

        _job.Complete();

        if (_dir.IsCreated) _dir.Dispose();
        if (_transformArray.isCreated) _transformArray.Dispose();
    }

    public override void Play()
    {
        if (_isPlaying) return;

        int length = _jobData.CountObjectCreated;

        _dir = new NativeArray<Vector3>(length, Allocator.Persistent);
        _transformArray = new TransformAccessArray(length);

        float deltaRotate = 360.0f / length;
        float currentRotate = 0;

        for (int index = 0; index < length; index++)
        {
            GameObject obj = Instantiate(_prefab, transform);
            obj.transform.rotation = Quaternion.Euler(0, currentRotate, 0);
            _transformArray.Add(obj.transform);

            _dir[index] = obj.transform.forward;

            currentRotate += deltaRotate;
        }

        _isPlaying = true;
    }

    private JobHandle CreateJob()
    {
        if (_isPlaying == false) return new();

        JobMove move = new JobMove() { DeltaTime = Time.deltaTime, Dir = _dir, Speed = _jobData.Speed };
        return move.Schedule(_transformArray);
    }

    private void Update()
    {
        if (_isPlaying == false) return;

        if (_job == null || _job.IsCompleted)
        {
            _job.Complete();
            _job = CreateJob();
        }
    }
}

[BurstCompile]
struct JobMove : IJobParallelForTransform
{
    public NativeArray<Vector3> Dir;
    public float DeltaTime, Speed;

    public void Execute(int index, TransformAccess transform)
    {
        transform.position += Dir[index] * Speed * DeltaTime;
    }
}