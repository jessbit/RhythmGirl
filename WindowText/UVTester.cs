using UnityEngine;

public class UVTester : MonoBehaviour
{
    public UVFixedMask maskSystem;

    void Update()
    {
        // 用鼠标控制窗口A
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Input.mousePosition;
            Vector2 canvasPos = new Vector2(mousePos.x - 960, mousePos.y - 540);
            maskSystem.MoveWindowA(canvasPos);
        }

        // 用方向键控制窗口B
        Vector2 movement = Vector2.zero;
        if (Input.GetKey(KeyCode.UpArrow)) movement.y += 100 * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow)) movement.y -= 100 * Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftArrow)) movement.x -= 100 * Time.deltaTime;
        if (Input.GetKey(KeyCode.RightArrow)) movement.x += 100 * Time.deltaTime;

        if (movement != Vector2.zero)
        {
            Vector2 currentPos = maskSystem.windowBPos;
            maskSystem.MoveWindowB(currentPos + movement);
        }
    }
}