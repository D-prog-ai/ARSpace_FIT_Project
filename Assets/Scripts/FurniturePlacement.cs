
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class FurniturePlacement : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;

    [Header("Furniture Catalogue")]
    public GameObject[] furniturePrefabs;

    private GameObject furniturePrefab;
    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private FurnitureItem selectedFurniture;
    private bool moveMode = false;

    void Start()
    {
        if (furniturePrefabs != null &&
            furniturePrefabs.Length > 0)
        {
            SelectFurnitureModel(0);
        }
    }

    void Update()
    {
        if (ARSession.state != ARSessionState.SessionTracking)
            return;

        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (!touch.press.wasPressedThisFrame)
            return;

        int touchId = touch.touchId.ReadValue();

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(touchId))
            return;

        Vector2 position = touch.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit objectHit))
        {
            FurnitureItem item =
                objectHit.collider.GetComponentInParent<FurnitureItem>();

            if (item != null)
            {
                SelectFurniture(item);
                moveMode = false;
                return;
            }
        }

        if (raycastManager.Raycast(
            position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (moveMode && selectedFurniture != null)
            {
                selectedFurniture.transform.SetPositionAndRotation(
                    hitPose.position,
                    selectedFurniture.transform.rotation
                );

                moveMode = false;
                return;
            }

            if (furniturePrefab == null)
                return;

            DeselectFurniture();

            GameObject newFurniture = Instantiate(
                furniturePrefab,
                hitPose.position,
                hitPose.rotation
            );

            FurnitureItem item =
                newFurniture.GetComponent<FurnitureItem>();

            if (item != null)
                SelectFurniture(item);
        }
    }

    // SELECT FURNITURE MODEL FROM CATALOGUE
    public void SelectFurnitureModel(int index)
    {
        if (furniturePrefabs == null ||
            index < 0 ||
            index >= furniturePrefabs.Length)
            return;

        furniturePrefab = furniturePrefabs[index];

        Debug.Log("Selected furniture model: " +
                  furniturePrefab.name);
    }

    void SelectFurniture(FurnitureItem item)
    {
        DeselectFurniture();

        selectedFurniture = item;
        selectedFurniture.Select();
    }

    void DeselectFurniture()
    {
        if (selectedFurniture != null)
        {
            selectedFurniture.Deselect();
            selectedFurniture = null;
        }
    }

    // MOVE
    public void MoveFurniture()
    {
        if (selectedFurniture != null)
            moveMode = true;
    }

    // ROTATE
    public void RotateFurniture()
    {
        if (selectedFurniture != null)
        {
            selectedFurniture.transform.Rotate(
                Vector3.up, 45f, Space.World
            );
        }
    }

    // INCREASE SIZE
    public void ScaleUp()
    {
        if (selectedFurniture != null)
            selectedFurniture.transform.localScale *= 1.1f;
    }

    // DECREASE SIZE
    public void ScaleDown()
    {
        if (selectedFurniture != null)
            selectedFurniture.transform.localScale *= 0.9f;
    }

    // DELETE
    public void DeleteFurniture()
    {
        if (selectedFurniture != null)
        {
            Destroy(selectedFurniture.gameObject);
            selectedFurniture = null;
            moveMode = false;
        }
    }
}
