using log4net.Util;
using UnityEngine;

namespace Please
{
    public class CameraController : MonoBehaviour
    {
        [Header("이동 설정")]
        public float moveSpeed = 10f;

        [Header("줌 설정")]
        public float zoomSpeed = 5f;
        public float minZoom = 2f;   
        public float maxZoom = 15f;  

        [Header("맵 이동 제한 (10x10 기준)")]
        public Vector2 xLimit = new Vector2(-2f, 12f); 
        public Vector2 zLimit = new Vector2(-2f, 12f); 

        private Camera cam;

        void Start()
        {
            
            cam = GetComponent<Camera>();
        }

        void Update()
        {
            HandleMovement();
            HandleZoom();
        }

        void HandleMovement()
        {
            float xInput = Input.GetAxisRaw("Horizontal");
            float zInput = Input.GetAxisRaw("Vertical");

            
            Vector3 moveDirection = new Vector3(xInput, 0f, zInput).normalized;

            
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);

           
            Vector3 clampedPosition = transform.position;
            clampedPosition.x = Mathf.Clamp(clampedPosition.x, xLimit.x, xLimit.y);
            clampedPosition.z = Mathf.Clamp(clampedPosition.z, zLimit.x, zLimit.y);
            transform.position = clampedPosition;
        }

        void HandleZoom()
        {
            
            float scrollInput = Input.mouseScrollDelta.y;

            if (scrollInput != 0)
            {
                if (cam.orthographic)
                {
                    
                    cam.orthographicSize -= scrollInput * zoomSpeed;
                    cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
                }
                else
                {
                   
                    Vector3 pos = transform.position;
                    pos.y -= scrollInput * zoomSpeed;
                    pos.y = Mathf.Clamp(pos.y, minZoom, maxZoom);
                    transform.position = pos;
                }
            }
        }

    }
    

}
