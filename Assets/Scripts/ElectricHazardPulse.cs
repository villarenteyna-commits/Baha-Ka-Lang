using System.Collections;
using UnityEngine;

public class ElectricHazardPulse : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float dangerousDuration = 1.5f;
    [SerializeField] private float safeDuration = 2.5f;

    [Header("Appearance")]
    [SerializeField] private Color dangerousColor = Color.white;
    [SerializeField] private Color safeColor =
        new Color(0.5f, 0.5f, 0.5f, 0.45f);

    private SpriteRenderer spriteRenderer;
    private Collider2D hazardCollider;
    private bool isDangerous;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hazardCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        StartCoroutine(PulseRoutine());
    }

    private IEnumerator PulseRoutine()
    {
        while (true)
        {
            SetDangerous(true);
            yield return new WaitForSeconds(dangerousDuration);

            SetDangerous(false);
            yield return new WaitForSeconds(safeDuration);
        }
    }

    private void SetDangerous(bool dangerous)
    {
        isDangerous = dangerous;

        if (hazardCollider != null)
        {
            hazardCollider.enabled = isDangerous;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color =
                isDangerous ? dangerousColor : safeColor;
        }
    }
}