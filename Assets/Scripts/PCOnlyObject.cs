using UnityEngine;

public class PCOnlyObject : MonoBehaviour
{
    void Awake()
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
            gameObject.SetActive(false);
        }
    }
}