using UnityEngine;
using UnityEngine.InputSystem;

public class saikoromove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current != null && Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.left * 5.0f;
            transform.Rotate(0,0,90,Space.World) ;

        }
        if (Keyboard.current != null && Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.right * 5.0f;
            transform.Rotate(0, 0, -90, Space.World);
        }
        if (Keyboard.current != null && Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.forward * 5.0f;
            transform.Rotate(90, 0, 0, Space.World);
        }
        if (Keyboard.current != null && Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            transform.position += Vector3.back * 5.0f;
            transform.Rotate(-90, 0, 0, Space.World);
        }

    }
}
