using UnityEngine;
using UnityEngine.UI;

public class QuickBackground : MonoBehaviour
{
    public Image backgroundImage;
    private bool isHidden = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            isHidden = !isHidden;
            backgroundImage.color = isHidden ? Color.black : Color.white;
        }
    }
}