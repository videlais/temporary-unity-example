using UnityEngine;

public class HealthHUD : MonoBehaviour
{
    [SerializeField]
    GameObject playerGO;

    [SerializeField, Min(0.01f)]
    float maxHealth = 100f;

    DamageScript ds;

    float fullWidth;
    RectTransform rectTransform;

    void Start()
    {
        ds = playerGO.GetComponent<DamageScript>();
        rectTransform = GetComponent<RectTransform>();
        fullWidth = rectTransform.rect.width;
    }

    void Update()
    {
        // Calculate fraction.
        float healthFraction = Mathf.Clamp01(ds.Health / maxHealth);

        // Adjust the horizontal width.
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fullWidth * healthFraction);
    }
}
