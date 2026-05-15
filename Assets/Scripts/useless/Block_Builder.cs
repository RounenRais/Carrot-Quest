using UnityEngine;

public class BlockBuilder : MonoBehaviour
{
    public enum PieceType { I, O, T, L, J, S, Z }
    public PieceType pieceType;
    public Sprite cellSprite;
    public Color pieceColor = Color.white;
    public Color outlineColor = Color.black;
    public float cellSize = 1f;
    public float outlineThickness = 0.1f; // border kalýnlýðý

    void Start()
    {
        BuildPiece();
    }

    void BuildPiece()
    {
        Vector2[] cells = GetCells(pieceType);

        foreach (Vector2 cell in cells)
        {
            // Ana cell objesi
            GameObject cellObj = new GameObject("Cell");
            cellObj.transform.parent = transform;
            cellObj.transform.localPosition = new Vector3(
                cell.x * cellSize,
                cell.y * cellSize,
                0
            );
            cellObj.transform.localScale = new Vector3(cellSize, cellSize, 1);

            // OUTLINE (arkada, biraz büyük)
            GameObject outline = new GameObject("Outline");
            outline.transform.parent = cellObj.transform;
            outline.transform.localPosition = Vector3.zero;
            outline.transform.localScale = new Vector3(
                1f + outlineThickness,
                1f + outlineThickness,
                1
            );
            SpriteRenderer outlineSr = outline.AddComponent<SpriteRenderer>();
            outlineSr.sprite = cellSprite;
            outlineSr.color = outlineColor;
            outlineSr.sortingOrder = 0;

            // ÝÇ KARE (önde, normal boyut)
            GameObject inner = new GameObject("Inner");
            inner.transform.parent = cellObj.transform;
            inner.transform.localPosition = Vector3.zero;
            inner.transform.localScale = Vector3.one;
            SpriteRenderer innerSr = inner.AddComponent<SpriteRenderer>();
            innerSr.sprite = cellSprite;
            innerSr.color = pieceColor;
            innerSr.sortingOrder = 1;

            // COLLIDER (ana objede)
            cellObj.AddComponent<BoxCollider2D>();
        }
    }
    public int GetMaxRotations()
    {
        switch (pieceType)
        {
            case PieceType.I: return 2; // dikey/yatay
            case PieceType.O: return 1; // dönmez
            case PieceType.T: return 4;
            case PieceType.L: return 4;
            case PieceType.J: return 4;
            case PieceType.S: return 2;
            case PieceType.Z: return 2;
            default: return 1;
        }
    }
    Vector2[] GetCells(PieceType type)
    {
        switch (type)
        {
            case PieceType.I:
                return new Vector2[] {
            new Vector2(0, -1.5f), new Vector2(0, -0.5f),
            new Vector2(0,  0.5f), new Vector2(0,  1.5f)
        };

            case PieceType.O:
                return new Vector2[] {
            new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f),
            new Vector2(-0.5f,  0.5f), new Vector2(0.5f,  0.5f)
        };

            case PieceType.T:
                return new Vector2[] {
            new Vector2(-1, 0.5f), new Vector2(0, 0.5f), new Vector2(1, 0.5f),
            new Vector2(0, -0.5f)
        };

            case PieceType.L:
                return new Vector2[] {
            new Vector2(-0.5f,  1), new Vector2(-0.5f, 0),
            new Vector2(-0.5f, -1), new Vector2(0.5f, -1)
        };

            case PieceType.J:
                return new Vector2[] {
            new Vector2(0.5f,  1), new Vector2(0.5f, 0),
            new Vector2(0.5f, -1), new Vector2(-0.5f, -1)
        };

            case PieceType.S:
                return new Vector2[] {
            new Vector2(0, 0.5f), new Vector2(1, 0.5f),
            new Vector2(-1, -0.5f), new Vector2(0, -0.5f)
        };

            case PieceType.Z:
                return new Vector2[] {
            new Vector2(-1, 0.5f), new Vector2(0, 0.5f),
            new Vector2(0, -0.5f), new Vector2(1, -0.5f)
        };

            default: return new Vector2[] { new Vector2(0, 0) };
        }
    }
}