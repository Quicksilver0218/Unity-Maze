using UnityEngine;

public class Mark : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out MarkDrawer drawer))
            drawer.SteppingMark = this;
    }
}
