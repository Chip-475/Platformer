using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    Camera camera;
    GameObject player;

    private void Awake()
    {
        camera = Camera.main;
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void LateUpdate()
    {
        Vector3 vec = player.transform.position;
        vec.z = camera.transform.position.z;
        camera.transform.position = vec;
    }
}
