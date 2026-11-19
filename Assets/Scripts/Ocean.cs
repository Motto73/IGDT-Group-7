using UnityEngine;

public class Ocean : MonoBehaviour
{
    public GameObject SeaPiece;
    public float TileScale = 10;
    public int InnerSize = 3;
    public int Size = 3;

    [ContextMenu("Gen!")]
    void Generate()
    {
        foreach (Transform c in GetComponentsInChildren<Transform>())
        {
            if (c != transform)
                DestroyImmediate(c.gameObject);
        }

        float baseSize = SeaPiece.transform.localScale.x * TileScale;

        // Inner grid
        int half = InnerSize / 2;

        for (int x = 0; x < InnerSize; x++)
        {
            for (int z = 0; z < InnerSize; z++)
            {
                CreateTile(
                    (x - (InnerSize - 1) * 0.5f) * baseSize,
                    (z - (InnerSize - 1) * 0.5f) * baseSize,
                    1,
                    0
                );
            }
        }

        // Half-width of the existing square
        float outerEdge = InnerSize * baseSize * 0.5f;

        // Outer rings
        for (int ring = 1; ring <= Size; ring++)
        {
            float scale = InnerSize * Mathf.Pow(3, ring - 1);
            float tileSize = baseSize * scale;

            float offset = outerEdge + tileSize * 0.5f;

            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    if (x == 0 && z == 0)
                        continue;

                    CreateTile(
                        x * offset,
                        z * offset,
                        scale,
                        ring
                    );
                }
            }

            outerEdge += tileSize;
        }
    }

    void CreateTile(float x, float z, float scale, int ring)
    {
        var obj = Instantiate(SeaPiece, transform);

        obj.transform.localPosition = new Vector3(x, -0.5f * ring, z);

        var original = SeaPiece.transform.localScale;

        obj.transform.localScale = new Vector3(
            original.x * scale,
            original.y,
            original.z * scale
        );
    }

    private void LateUpdate()
    {
        var p = GameManager.Singleton.LocalPlayer.transform.position;
        transform.position = new Vector3(p.x, transform.position.y, p.z);
    }
}
