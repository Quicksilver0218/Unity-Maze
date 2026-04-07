using StarterAssets;
using UnityEngine;

public class Target : MonoBehaviour
{
    private Collider player;

    void Update()
    {
        if (player)
            transform.position = player.transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<FirstPersonController>())
            player = other;
    }
}
