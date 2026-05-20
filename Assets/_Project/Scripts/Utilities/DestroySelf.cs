using UnityEngine;

public class DestroySelf : MonoBehaviour
{
    [SerializeField]
    private float selfDestructionDelay = 2f;

    private void Start()
    {
        Destroy(gameObject, selfDestructionDelay);
    }
}
