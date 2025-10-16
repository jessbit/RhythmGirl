using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public GameObject TutorialUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameManager.Instance.PauseGame();
        TutorialUI.SetActive(true);
    }

    public void Close()
    {
        TutorialUI.SetActive(false);
    }
}
