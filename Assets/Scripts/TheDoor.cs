using UnityEngine;

public class TheDoor:MonoBehaviour
{
    public TetrisManager tetrisManager;
    public GameObject gameObject;



    void Update() {
        if (tetrisManager.phase1Complete) { 
        Transform.Destroy(gameObject);
        }
    }

}
