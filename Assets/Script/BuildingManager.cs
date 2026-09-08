using UnityEngine;
namespace Please
{
    public class BuildingManager : MonoBehaviour
    {
        [Header("필수 연결 오브젝트")]
        public GameObject buildingPrefab; 
        public Grid mapGrid;              

        [Header("맵 범위 (0 ~ 10 구역)")]
        public int mapWidth = 10;
        public int mapHeight = 10;

        private GameObject[,] gridMap = new GameObject[10, 10];
        private Camera mainCamera;

        private GameObject selectedBuilding = null;
        private Vector3Int originalCellPos;
        private bool isDragging = false;

        void Start()
        {
            mainCamera = Camera.main;
        }

        void Update()
        {
            HandleInput();
        }

        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnPointerDown();
            }

            if (Input.GetMouseButton(0) && isDragging)
            {
                OnPointerDrag();
            }

            if (Input.GetMouseButtonUp(0) && isDragging)
            {
                OnPointerUp();
            }
        }

        void OnPointerDown()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.CompareTag("Building"))
                {
                    selectedBuilding = hit.collider.gameObject;

                    originalCellPos = mapGrid.WorldToCell(selectedBuilding.transform.position);

                    gridMap[originalCellPos.x, originalCellPos.z] = null;

                    Collider col = selectedBuilding.GetComponent<Collider>();
                    if (col != null) col.enabled = false;

                    isDragging = true;
                    ShowBuildingDetail(selectedBuilding);
                }
              
                else if (hit.collider.CompareTag("Ground"))
                {
                    Vector3Int cellPos = mapGrid.WorldToCell(hit.point);

                    if (IsValidGridPos(cellPos) && gridMap[cellPos.x, cellPos.z] == null)
                    {
                        Vector3 spawnPos = mapGrid.GetCellCenterWorld(cellPos);
                        spawnPos.y = 0.5f;

                        GameObject newBuilding = Instantiate(buildingPrefab, spawnPos, Quaternion.identity);
                        gridMap[cellPos.x, cellPos.z] = newBuilding;

                        Debug.Log($"[건물 생성 성공] 위치: ({cellPos.x}, {cellPos.z})");
                    }
                }
            }
        }

        void OnPointerDrag()
        {
            if (selectedBuilding == null) return;

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.CompareTag("Ground"))
                {
                    Vector3Int targetCellPos = mapGrid.WorldToCell(hit.point);

                    if (IsValidGridPos(targetCellPos))
                    {
                        Vector3 newPos = mapGrid.GetCellCenterWorld(targetCellPos);
                        newPos.y = 0.5f;
                        selectedBuilding.transform.position = newPos;
                    }
                }
            }
        }

        void OnPointerUp()
        {
            if (selectedBuilding == null) return;

            Collider col = selectedBuilding.GetComponent<Collider>();
            if (col != null) col.enabled = true;

            Vector3Int targetCellPos = mapGrid.WorldToCell(selectedBuilding.transform.position);

            if (IsValidGridPos(targetCellPos) && gridMap[targetCellPos.x, targetCellPos.z] == null)
            {
                gridMap[targetCellPos.x, targetCellPos.z] = selectedBuilding;
                Debug.Log($"[이동 완료] ({originalCellPos.x}, {originalCellPos.z}) -> ({targetCellPos.x}, {targetCellPos.z})");
            }
            else
            {
                Vector3 originalWorldPos = mapGrid.GetCellCenterWorld(originalCellPos);
                originalWorldPos.y = 0.5f;
                selectedBuilding.transform.position = originalWorldPos;
                gridMap[originalCellPos.x, originalCellPos.z] = selectedBuilding;

                Debug.LogWarning("해당 위치에는 건물을 놓을 수 없어 원위치로 돌아갑니다.");
            }

            selectedBuilding = null;
            isDragging = false;
        }

        bool IsValidGridPos(Vector3Int cellPos)
        {
            return cellPos.x >= 0 && cellPos.x < mapWidth && cellPos.z >= 0 && cellPos.z < mapHeight;
        }

        void ShowBuildingDetail(GameObject building)
        {
            Debug.Log($"[건물 선택 완료] 선택된 건물 이름: {building.name}");
            
        }
    }
}