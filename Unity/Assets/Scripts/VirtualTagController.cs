using UnityEngine;
using System.Collections;

public class VirtualTagController : MonoBehaviour
{
    [Header("Settings")]
    public Camera playerCamera;
    public float tagRange = 20f;
    public float cooldown = 1.5f;

    [Header("Effects")]
    public GameObject tagEffect;

    private bool canTag = true;

    public void FireTag()
    {
        if (!canTag)
            return;

        StartCoroutine(TagCooldown());

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, tagRange))
        {
            Debug.Log("Virtual Tag: " + hit.collider.name);

            if (tagEffect != null)
            {
                GameObject effect = Instantiate(
                    tagEffect,
                    hit.point,
                    Quaternion.LookRotation(hit.normal)
                );

                Destroy(effect, 1.5f);
            }

            PlayerTag target = hit.collider.GetComponent<PlayerTag>();

            if (target != null)
            {
                target.ReceiveTag();
            }
        }
    }

    IEnumerator TagCooldown()
    {
        canTag = false;
        yield return new WaitForSeconds(cooldown);
        canTag = true;
    }
}
