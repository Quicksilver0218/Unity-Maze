using StarterAssets;
using UnityEngine;

[RequireComponent(typeof(StarterAssetsInputs))]
public class MarkDrawer : MonoBehaviour
{
    [SerializeField]
    private GameObject markPrefab;
    public Mark SteppingMark { set; private get; }
    private StarterAssetsInputs inputs;

    void Start()
    {
        inputs = GetComponent<StarterAssetsInputs>();
    }

    void FixedUpdate()
    {
        if (inputs.jump)
        {
            if (SteppingMark)
                Destroy(SteppingMark.gameObject);
            else
                Instantiate(markPrefab, transform.position, transform.rotation);
            inputs.JumpInput(false);
        }
        SteppingMark = null;
    }
}
