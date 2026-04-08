using UnityEngine;

public class HookHeadTrigger : MonoBehaviour
{
    private HookController hookController;

    public void Initialize(HookController controller)
    {
        hookController = controller;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hookController != null)
        {
            hookController.OnHookHeadHitTrigger(other);
        }
    }
}
