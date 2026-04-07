using UnityEngine;

public class ForceRebuildLayout : MonoBehaviour
{
    void Start()
    {
        Canvas.ForceUpdateCanvases();
    }
}
