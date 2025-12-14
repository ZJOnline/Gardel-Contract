using UnityEngine;
using System.Collections;

namespace GPCommon
{
    /// <summary>
    /// Drag gameObject with a constant y position, I found a mathematic way to deal with
    /// </summary>
    public class DragWithConstantY : MonoBehaviour
    {
        public IDragActionHandler handler;

        private float tanA;
        private float worldY;
        private float offsetX;
        private float offsetY;

        private bool isDown;

        void OnMouseDown()
        {
            isDown = true;

            worldY = transform.position.y;

            // Keep offset to avoid that "jumps" to where the cursor is pointing when it's clicked
            Vector3 curMousePos = Camera.main.WorldToScreenPoint(transform.position);
            offsetX = Input.mousePosition.x - curMousePos.x;
            offsetY = Input.mousePosition.y - curMousePos.y;

            // The angle between horizon and camera is the key to solve this problem
            tanA = Mathf.Tan(Mathf.Deg2Rad * Camera.main.transform.rotation.eulerAngles.x);

            if (handler != null) handler.OnActionMouseDown(gameObject);
        }

        void OnMouseDrag()
        {
            Vector3 screenWorldPostion = Camera.main.ScreenToWorldPoint(
                new Vector3(Input.mousePosition.x - offsetX, Input.mousePosition.y - offsetY, transform.position.z));

            float distY = worldY - screenWorldPostion.y;
            float distZ = distY / tanA;
            float worldZ = screenWorldPostion.z + distZ;

            Vector3 targetPosition = new Vector3(screenWorldPostion.x, worldY, worldZ);
            transform.position = targetPosition;
        }

        void OnMouseUp()
        {
            if (isDown && handler != null) handler.OnActionMouseUp(gameObject);

            isDown = false;
        }
    }
}