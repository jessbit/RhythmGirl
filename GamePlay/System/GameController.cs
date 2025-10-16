using UnityEngine;

public class GameController : MonoBehaviour
{
    protected GameManager m_game => GameManager.Instance;
    
    public virtual void LoadScene(string scene) => m_game.Load(scene);
}