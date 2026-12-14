using UnityEngine;

/// <summary>
/// Lie un objet 3D à une salle du JSON via son identifiant.
/// À placer sur le mesh de la salle, ou sur un marqueur temporaire.
/// </summary>
[DisallowMultipleComponent]
public class RoomMarker : MonoBehaviour
{
    [SerializeField] private string roomId;
    [SerializeField] private Renderer[] renderersOverride;

    private MaterialPropertyBlock propertyBlock;
    private Renderer[] cachedRenderers;
    private Color currentColor = Color.gray;
    private bool highlighted;
    private int baseColorId;
    private int colorId;
    private bool idsReady;

    public string RoomId => roomId;

    public void SetRoomId(string id)
    {
        roomId = id;
    }

    public void ApplyAvailabilityColor(Color color, bool highlight)
    {
        currentColor = color;
        highlighted = highlight;
        RefreshColor();
    }

    public void SetHighlighted(bool highlight)
    {
        highlighted = highlight;
        RefreshColor();
    }

    private void EnsureReady()
    {
        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        if (!idsReady)
        {
            baseColorId = Shader.PropertyToID("_BaseColor");
            colorId = Shader.PropertyToID("_Color");
            idsReady = true;
        }
    }

    private void RefreshColor()
    {
        EnsureReady();

        Color color = highlighted
            ? Color.Lerp(currentColor, Color.white, 0.45f)
            : currentColor;

        Renderer[] renderers = GetTargetRenderers();
        if (renderers == null)
            return;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(baseColorId, color);
            propertyBlock.SetColor(colorId, color);
            renderer.SetPropertyBlock(propertyBlock);
        }
    }

    private Renderer[] GetTargetRenderers()
    {
        if (renderersOverride != null && renderersOverride.Length > 0)
            return renderersOverride;

        if (cachedRenderers == null || cachedRenderers.Length == 0)
            cachedRenderers = GetComponentsInChildren<Renderer>(true);

        return cachedRenderers;
    }

    private void OnValidate()
    {
        cachedRenderers = null;
    }
}
