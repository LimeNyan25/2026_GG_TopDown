
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FindShadowCaster : MonoBehaviour
{
    void Start()
    {
        ShadowCaster2D[] shadows =
            FindObjectsByType<ShadowCaster2D>(
                FindObjectsSortMode.None
            );

        Debug.Log("ShadowCaster2D 개수: " + shadows.Length);

        foreach (ShadowCaster2D shadow in shadows)
        {
            Debug.Log(
                "ShadowCaster 발견: " +
                shadow.gameObject.name,
                shadow.gameObject
            );
        }
    }
}
