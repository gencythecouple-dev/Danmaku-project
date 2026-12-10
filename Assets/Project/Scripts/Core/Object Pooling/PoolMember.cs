using UnityEngine;
using UnityEngine.Pool;

public class PoolMember : MonoBehaviour
{
    public ObjectPool<GameObject> Owner { get; set; }
}