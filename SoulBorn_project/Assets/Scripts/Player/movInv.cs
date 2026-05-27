using UnityEngine;
using UnityEngine.InputSystem;

public class movInv : MonoBehaviour
{
    private Transform player;
    private float fixedY;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        fixedY = transform.position.y;
    }

    void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            fixedY,
            transform.position.z
        );
    }

}
