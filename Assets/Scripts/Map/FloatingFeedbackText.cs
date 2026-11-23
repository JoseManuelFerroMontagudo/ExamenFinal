using UnityEngine;

/// <summary>Texto flotante temporal en el mundo (TextMesh, sin dependencias de TMP).</summary>
public class FloatingFeedbackText : MonoBehaviour
{
    TextMesh tm;
    float age, duration = 1.4f, riseSpeed = 0.8f;
    Color baseColor;

    public static FloatingFeedbackText Spawn(Vector3 position, string text, Color color)
    {
        var go = new GameObject("FloatingFeedbackText");
        go.transform.position = new Vector3(position.x, position.y, -1f);
        var f = go.AddComponent<FloatingFeedbackText>();
        f.Setup(text, color);
        return f;
    }

    void Setup(string text, Color color)
    {
        baseColor = color;
        tm = gameObject.AddComponent<TextMesh>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        tm.text = text;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.fontSize = 64;
        tm.characterSize = 0.06f;
        tm.fontStyle = FontStyle.Bold;
        tm.color = color;
        var mr = GetComponent<MeshRenderer>();
        mr.sharedMaterial = font.material;
        mr.sortingOrder = 30;
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        transform.position += Vector3.up * riseSpeed * Time.unscaledDeltaTime;
        float t = age / duration;
        var c = baseColor; c.a = t < 0.6f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
        tm.color = c;
        if (age >= duration) Destroy(gameObject);
    }
}

