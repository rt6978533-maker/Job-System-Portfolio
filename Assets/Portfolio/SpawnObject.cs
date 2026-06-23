using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    [SerializeField] private Bomb _prefab;
    [SerializeField] private Transform _position;

    public void Spawn()
    {
        Bomb bomb = Instantiate(_prefab, _position.position, Quaternion.identity);
    }
}
