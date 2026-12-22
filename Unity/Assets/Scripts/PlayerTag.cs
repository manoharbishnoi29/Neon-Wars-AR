using UnityEngine;

public class PlayerTag : MonoBehaviour
{
    public int scoreValue = 10;

    public void ReceiveTag()
    {
        Debug.Log("Player Tagged!");

        // Virtual tag event
        // Multiplayer score system will connect here.
    }
}
