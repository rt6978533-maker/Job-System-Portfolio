using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bomb : MonoBehaviour
{
    [SerializeField] private Effect _prefabEffect;

    private void OnCollisionEnter(Collision collision)
    {
        if (_prefabEffect == null)
        {
            Debug.LogError("_waveSystem is null.");
            return;
        }

        Effect f = Instantiate(_prefabEffect, transform.position, Quaternion.identity);
        f.Play();

        Destroy(gameObject);
    }
}
