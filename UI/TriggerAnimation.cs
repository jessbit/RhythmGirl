using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerAnimation : MonoBehaviour
{
    [SerializeField]
    private Animator animatorContinue;
    [SerializeField]
    private Animator animatorReopen;
    [SerializeField]
    private Animator animatorBreak;
    
    public void PlayContContinueAnim()
    {
        animatorContinue.SetTrigger("Play");
        GameManager.Instance.PlayEffect(3);
    }
    public void PlayReopeAnim()
    {
        animatorReopen.SetTrigger("Play");
        GameManager.Instance.PlayEffect(3);
    }
    public void PlayBreakAnim()
    {
        animatorBreak.SetTrigger("Play");
        GameManager.Instance.PlayEffect(3);
    }
}
