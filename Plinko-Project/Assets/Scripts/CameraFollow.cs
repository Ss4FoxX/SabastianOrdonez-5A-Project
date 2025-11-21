using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Update is called once per frame

    public Camera camera;
    public GameObject Player;
    public GameObject Disc;
    public float lerpRate = 0.5f;
    void FixedUpdate()
    {
        Vector3 targetPosition; 
        if (Disc == null)
        {
            targetPosition = Player.transform.position;
        }
        else
        {
            targetPosition = Disc.transform.position;
        }
        targetPosition.x = 0;
        targetPosition.z = camera.transform.position.z;

        camera.transform.position = Vector3.Lerp(camera.transform.position, targetPosition, lerpRate);
    }
    public void FollowDisc(GameObject Disc)
    {
        this.Disc = Disc;
    }
}
