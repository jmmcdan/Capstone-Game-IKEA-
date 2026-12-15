using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class OpenShelfGUI : MonoBehaviour
{
    public GameObject proximityText;
    public Transform shelfView;
    public Transform cam;
    public float playerActivateDistance;
    public Vector3 originalCamCoords;
    public Quaternion originalCamRotation;
    public PlayerMovement playerMovement;
    public Renderer playerRenderer;
    public float sweepDuration = 0.65f;
    bool active = false;
    public static bool inView = false;
    public static bool isMoving = false;
    public ShelfItems currentShelf;

    // Update is called once per frame
    private void Update()
    {
        RaycastHit hit;
        active = Physics.Raycast(cam.position, cam.TransformDirection(Vector3.forward), out hit, playerActivateDistance);
        proximityText.SetActive(false);

        if (active == true && hit.transform.CompareTag("Shelf") == true && !inView && !isMoving)
        {
            proximityText.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E) && active == true && hit.transform.CompareTag("Shelf") == true && !inView)
            {
                if (hit.transform != null && inView == false && isMoving == false)
                {
                    currentShelf = hit.transform.GetComponentInParent<ShelfItems>();
                    if (currentShelf != null)
                    {
                        currentShelf.EnableItems();
                    }
                    originalCamCoords = Camera.main.transform.position;
                    originalCamRotation = Camera.main.transform.rotation;
                    StartCoroutine(TransitionToShelfView());
                }
            }
        }
        if (inView == true && isMoving == false && Input.GetKeyDown(KeyCode.E))
        {
            if (currentShelf != null)
            {
                currentShelf.DisableItems();
            }
            currentShelf = null;
            StartCoroutine(TransitionFromShelfView());
        }
    }

    private IEnumerator TransitionToShelfView()
    {
        isMoving = true;
        playerRenderer.enabled = false;
        playerMovement.enabled = false;
        yield return null;
        float timer = 0;
        while (timer < sweepDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / sweepDuration;
            progress = Mathf.SmoothStep(0f, 1f, progress);
            Camera.main.transform.position = Vector3.Lerp(originalCamCoords, shelfView.position, progress);
            Camera.main.transform.rotation = Quaternion.Slerp(originalCamRotation, shelfView.rotation, progress);
            yield return null;
        }
        Camera.main.transform.position = shelfView.position;
        Camera.main.transform.rotation = shelfView.rotation;
        yield return null;
        inView = true;
        isMoving = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private IEnumerator TransitionFromShelfView()
    {
        isMoving = true;
        playerRenderer.enabled = true;
        yield return null;
        float timer = 0;
        while (timer < sweepDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / sweepDuration;
            progress = Mathf.SmoothStep(0f, 1f, progress);
            Camera.main.transform.position = Vector3.Lerp(shelfView.position, originalCamCoords, progress);
            Camera.main.transform.rotation = Quaternion.Slerp(shelfView.rotation, originalCamRotation, progress);
            yield return null;
        }
        Camera.main.transform.position = originalCamCoords;
        Camera.main.transform.rotation = originalCamRotation;
        yield return null;
        inView = false;
        isMoving = false;
        playerMovement.enabled = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
