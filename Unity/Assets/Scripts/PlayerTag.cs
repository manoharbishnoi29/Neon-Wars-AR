using UnityEngine;

public class PlayerTag : MonoBehaviour
{
    public int scoreValue = 10;

    public void ReceiveTag()
    {
        if (MatchManager.Instance != null)
        {
            MatchManager.Instance.AddPlayerScore(scoreValue);
        }

        Debug.Log("Virtual Tag Registered!");
    }
}
