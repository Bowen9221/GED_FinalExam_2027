using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ERAGANX.DestructionPro.Demo
{
    public class TestMouseClick : MonoBehaviour
    {
        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

                if (hit.collider != null)
                {
                    Mobile2DExploder exploder = hit.collider.GetComponent<Mobile2DExploder>();
                    if (exploder != null)
                    {
                        exploder.Explode();
                    }
                }
            }
#endif
        }
    }
}
