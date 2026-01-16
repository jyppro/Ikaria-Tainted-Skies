using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform objectTofollow;
    public Transform playerToIgnore;
    public float followSpeed = 10f;
    public float sensitivity = 100f;
    public float clampAngle = 70f;
    public float glidingAngle = -10f;

    public static float rotX;
    private float rotY;

    public Transform realCamera;
    public Vector3 dirNormarized;
    public Vector3 finalDir;
    public float smoothness = 10f;

    public float minDistance;
    public float maxDistance;
    public float finalDistance;

    void Start()
    {
        rotX = transform.localRotation.eulerAngles.x;
        rotY = transform.localRotation.eulerAngles.y;

        dirNormarized = realCamera.localPosition.normalized;
    }

    void Update()
    {
        if (!Interaction.Isinteract)
        {
            rotX -= Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;
            rotY += Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;

            if (PlayerMovement.gliding && !PlayerMovement.toggleCameraRotation)
            {
                rotX = Mathf.Lerp(rotX, Mathf.Clamp(rotX, glidingAngle, clampAngle), 0.1f);
            }
            else
            {
                rotX = Mathf.Clamp(rotX, -clampAngle, clampAngle);
            }

            Quaternion rot = Quaternion.Euler(rotX, rotY, 0);
            transform.rotation = rot;
        }

        transform.position = Vector3.MoveTowards(transform.position, objectTofollow.position, followSpeed * Time.deltaTime);

        finalDir = transform.TransformPoint(dirNormarized * maxDistance);

        RaycastHit hit;
        
        if (Physics.Linecast(transform.position, finalDir, out hit) && hit.transform != playerToIgnore)
        {
            finalDistance = Mathf.Clamp(hit.distance, minDistance, maxDistance);
        }
        else
        {
            finalDistance = maxDistance;
        }

        realCamera.localPosition = Vector3.Lerp(realCamera.localPosition, dirNormarized * finalDistance, Time.deltaTime * smoothness);
    }
}