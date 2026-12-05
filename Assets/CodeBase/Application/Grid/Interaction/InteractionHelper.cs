using UnityEngine;
using UnityEngine.EventSystems;

namespace CodeBase.Application.Grid.Interaction
{
    public static class InteractionHelper
    {
        public static bool CheckRaycastFromMousePosition(Camera camera, out RaycastHit raycastHit)
        {
            raycastHit = default;
            
            return Physics.Raycast(
                new Ray(camera.ScreenToWorldPoint(Input.mousePosition), camera.transform.forward),
                out raycastHit
            );
        }

        public static bool CheckRaycastFromMousePositionNonUi(Camera camera, out RaycastHit raycastHit)
        {
            raycastHit = default;

            return CheckRaycastFromMousePosition(camera, out raycastHit) &&
                   !EventSystem.current.IsPointerOverGameObject();
        }
    }
}