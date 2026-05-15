using UnityEngine;

public class TetrisManager : MonoBehaviour
{
    [Header("Level Data")]
    [TextArea(15, 20)]
    public string levelLayout =
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "........\n" +
    "XX....XX\n" +
    "........\n" +
    "XXX..XXX\n" +
    "........\n" +
    "XXXXXXXX";
    // GRID AYARLARI
    public int gridWidth = 8;     // sütun sayısı
    public int gridHeight = 15;
    [Header("Level Ayarları")]
    public int totalBlocks = 5;       // Bu levelda kaç blok düşecek
    private int blocksRemaining;      // Kalan blok sayısı
    public bool phase1Complete = false;
    // satır sayısı
    public enum PieceType { I, O, T, L, J, S, Z }

    // Grid'in kendisi — int dizisi
    private GameObject[,] grid;
    [Header("Görsel")]
    public Sprite cellSprite;     // Hücre sprite'ı
    public Color pieceColor = Color.cyan;
    public float fallInterval = 0.8f;  // Kaç saniyede bir aşağı insin
    private float fallTimer = 0f;

    private Color currentPieceColor;
    void Start()
    {
        grid = new GameObject[gridWidth, gridHeight];
        blocksRemaining = totalBlocks;
        LoadLevel();
        SpawnPiece();

    }

    void Update()
    {
        if (phase1Complete) return;

        // Otomatik düşme
        fallTimer += Time.deltaTime;
        if (fallTimer >= fallInterval)
        {
            fallTimer = 0f;
            MovePieceDown();
        }

        // Yatay hareket
        if (Input.GetKeyDown(KeyCode.A))
        {
            TryMove(new Vector2Int(-1, 0));
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            TryMove(new Vector2Int(1, 0));
        }

        // Hızlı düşürme (S basılı oldukça hızlı in)
        if (Input.GetKey(KeyCode.S))
        {
            fallTimer += Time.deltaTime * 10f;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            TryRotate();
        }
    }
    void TryMove(Vector2Int direction)
    {
        Vector2Int newPosition = piecePosition + direction;
        Vector2Int[] cells = currentCells;

        if (CanPlace(newPosition, cells))
        {
            piecePosition = newPosition;
            UpdatePieceVisual();
        }
    }
    Vector2Int[] GetPieceCells(PieceType type)
    {
        switch (type)
        {
            case PieceType.I:
                return new Vector2Int[] {
                new Vector2Int(0,0), new Vector2Int(0,1),
                new Vector2Int(0,2), new Vector2Int(0,3)
            };

            case PieceType.O:
                return new Vector2Int[] {
                new Vector2Int(0,0), new Vector2Int(1,0),
                new Vector2Int(0,1), new Vector2Int(1,1)
            };

            case PieceType.T:
                return new Vector2Int[] {
                new Vector2Int(0,0), new Vector2Int(1,0),
                new Vector2Int(2,0), new Vector2Int(1,1)
            };

            case PieceType.L:
                return new Vector2Int[] {
                new Vector2Int(0,0), new Vector2Int(0,1),
                new Vector2Int(0,2), new Vector2Int(1,2)
            };

            case PieceType.J:
                return new Vector2Int[] {
                new Vector2Int(1,0), new Vector2Int(1,1),
                new Vector2Int(0,2), new Vector2Int(1,2)
            };

            case PieceType.S:
                return new Vector2Int[] {
                new Vector2Int(1,0), new Vector2Int(2,0),
                new Vector2Int(0,1), new Vector2Int(1,1)
            };

            case PieceType.Z:
                return new Vector2Int[] {
                new Vector2Int(0,0), new Vector2Int(1,0),
                new Vector2Int(1,1), new Vector2Int(2,1)
            };

            default:
                return new Vector2Int[] { new Vector2Int(0, 0) };
        }
    }
    // AKTİF PARÇA (şu an düşmekte olan)
    private GameObject activePiece;
    private Vector2Int piecePosition;  // gridde nerede (sütun, satır)
    private PieceType currentType;
    private Vector2Int[] currentCells;
    void SpawnPiece()
    {
        int rand = Random.Range(0, 7);
        currentType = (PieceType)rand;
        piecePosition = new Vector2Int(gridWidth / 2 - 1, gridHeight - 4);
        currentCells = GetPieceCells(currentType);

        // Rastgele renk üret
        currentPieceColor = new Color(
            Random.Range(0.3f, 1f),
            Random.Range(0.3f, 1f),
            Random.Range(0.3f, 1f)
        );

        CreateVisual();
        Debug.Log("Parça oluştu: " + currentType);
    }
    void CreateVisual()
    {
        activePiece = new GameObject("ActivePiece");

        foreach (Vector2Int cell in currentCells)
        {
            GameObject cellObj = new GameObject("Cell");
            cellObj.transform.parent = activePiece.transform;
            cellObj.transform.localPosition = new Vector3(cell.x, cell.y, 0);

            GameObject outline = new GameObject("Outline");
            outline.transform.parent = cellObj.transform;
            outline.transform.localPosition = Vector3.zero;
            outline.transform.localScale = new Vector3(1f, 1f, 1f);
            SpriteRenderer outlineSr = outline.AddComponent<SpriteRenderer>();
            outlineSr.sprite = cellSprite;
            outlineSr.color = Color.black;
            outlineSr.sortingOrder = 0;

            GameObject inner = new GameObject("Inner");
            inner.transform.parent = cellObj.transform;
            inner.transform.localPosition = Vector3.zero;
            inner.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
            SpriteRenderer innerSr = inner.AddComponent<SpriteRenderer>();
            innerSr.sprite = cellSprite;
            innerSr.color = currentPieceColor;
            innerSr.sortingOrder = 1;

            cellObj.AddComponent<BoxCollider2D>();
            cellObj.layer = LayerMask.NameToLayer("Ground");

        }

        UpdatePieceVisual();
    }
    // Grid pozisyonunu dünya pozisyonuna çevir, parçayı oraya koy
    void MovePieceDown()
    {
        Vector2Int newPosition = piecePosition + new Vector2Int(0, -1);
        Vector2Int[] cells = currentCells;
        if (CanPlace(newPosition, cells))
        {
            // Yerleşebilir → in
            piecePosition = newPosition;
            UpdatePieceVisual();
        }
        else
        {
            // Yerleşemez → parça donsun
            LockPiece();
        }
    }

    void LockPiece()
    {
        Vector2Int[] cells = currentCells;

        // Önce tüm cell'leri topla (parent'tan kopmadan)
        GameObject[] cellObjs = new GameObject[cells.Length];
        for (int i = 0; i < cells.Length; i++)
        {
            cellObjs[i] = activePiece.transform.GetChild(i).gameObject;
        }

        // Sonra her cell'i kopart ve grid'e kaydet
        for (int i = 0; i < cells.Length; i++)
        {
            int gridX = piecePosition.x + cells[i].x;
            int gridY = piecePosition.y + cells[i].y;

            if (gridY >= 0 && gridY < gridHeight && gridX >= 0 && gridX < gridWidth)
            {
                cellObjs[i].transform.parent = null;
                grid[gridX, gridY] = cellObjs[i];
            }
        }

        Destroy(activePiece);
        Debug.Log("Parça donduruldu");

        ClearFullRows();
        blocksRemaining--;
        Debug.Log("Kalan blok: " + blocksRemaining);

        // Hala blok kaldı mı?
        if (blocksRemaining > 0)
        {
            SpawnPiece();
        }
        else
        {
            Debug.Log("FAZ 1 BİTTİ! Tüm bloklar düştü");
            phase1Complete = true;
        }
    }
    void UpdatePieceVisual()
    {
        activePiece.transform.position = new Vector3(
            piecePosition.x - gridWidth / 2f + 0.5f,
            piecePosition.y - gridHeight / 2f + 0.5f,
            0
        );
    }
    bool CanPlace(Vector2Int position, Vector2Int[] cells)
    {
        foreach (Vector2Int cell in cells)
        {
            // Hücrenin asıl grid pozisyonu
            int gridX = position.x + cell.x;
            int gridY = position.y + cell.y;

            // Grid sınırlarının dışında mı?
            if (gridX < 0 || gridX >= gridWidth) return false;
            if (gridY < 0) return false;
            // Yukarıdan taşma → kabul et (parça oluşurken üstte olabilir)
            if (gridY >= gridHeight) continue;

            // O hücre dolu mu?
            if (grid[gridX, gridY] != null) return false;
        }

        return true;
    }
    void ClearFullRows()
    {
        for (int y = 0; y < gridHeight; y++)
        {
            if (IsRowFull(y))
            {
                ClearRow(y);
                MoveRowsDown(y);
                y--; // Aynı y'yi tekrar kontrol et (yukarıdan kayan satırlar var)
            }
        }
    }

    bool IsRowFull(int y)
    {
        for (int x = 0; x < gridWidth; x++)
        {
            if (grid[x, y] == null) return false;
        }
        return true;
    }

    void ClearRow(int y)
    {
        for (int x = 0; x < gridWidth; x++)
        {
            Destroy(grid[x, y]);
            grid[x, y] = null;
        }

        Debug.Log("Satır temizlendi: " + y);
    }
    void MoveRowsDown(int startY)
    {
        // startY üstündeki tüm satırları 1 aşağı kaydır
        for (int y = startY; y < gridHeight - 1; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                grid[x, y] = grid[x, y + 1];
                grid[x, y + 1] = null;

                // Görseli de aşağı kaydır
                if (grid[x, y] != null)
                {
                    Vector3 pos = grid[x, y].transform.position;
                    pos.y -= 1;
                    grid[x, y].transform.position = pos;
                }
            }
        }

    }
    void TryRotate()
    {
        // O parçası dönmez (kare zaten dönse de farketmez)
        if (currentType == PieceType.O) return;

        // Yeni hücreleri hesapla (90° saat yönünde)
        Vector2Int[] rotatedCells = new Vector2Int[currentCells.Length];
        for (int i = 0; i < currentCells.Length; i++)
        {
            // Saat yönünde döndürme: (x, y) → (y, -x)
            rotatedCells[i] = new Vector2Int(currentCells[i].y, -currentCells[i].x);
        }

        // Negatif değerleri düzelt (sol-alt köşeyi 0,0 yap)
        int minX = 0;
        int minY = 0;
        foreach (Vector2Int cell in rotatedCells)
        {
            if (cell.x < minX) minX = cell.x;
            if (cell.y < minY) minY = cell.y;
        }

        for (int i = 0; i < rotatedCells.Length; i++)
        {
            rotatedCells[i] = new Vector2Int(
                rotatedCells[i].x - minX,
                rotatedCells[i].y - minY
            );
        }

        // O pozisyonda yerleşebilir mi?
        if (CanPlace(piecePosition, rotatedCells))
        {
            // Mevcut görseli yok et
            Destroy(activePiece);

            // Yeni hücreleri kaydet
            currentCells = rotatedCells;

            // Yeni görseli oluştur
            CreateVisual();
        }
    }
    void LoadLevel()
    {
        // String'i satırlara böl
        string[] lines = levelLayout.Split('\n');

        // Tersten oku (string üstten yazılıyor ama grid alttan başlıyor)
        for (int i = 0; i < lines.Length; i++)
        {
            int y = lines.Length - 1 - i;  // Ters çevir

            if (y >= gridHeight) continue;  // Grid'in dışına taşıyorsa atla

            string line = lines[i];

            for (int x = 0; x < line.Length; x++)
            {
                if (x >= gridWidth) break;  // Grid'in dışına taşıyorsa dur

                if (line[x] == 'X')
                {
                    CreateStaticCell(x, y);
                }
            }
        }
    }

    void CreateStaticCell(int x, int y)
    {
        // Cell objesini oluştur
        GameObject cellObj = new GameObject("StaticCell");
        cellObj.transform.position = new Vector3(
            x - gridWidth / 2f + 0.5f,
            y - gridHeight / 2f + 0.5f,
            0
        );

        // Outline
        GameObject outline = new GameObject("Outline");
        outline.transform.parent = cellObj.transform;
        outline.transform.localPosition = Vector3.zero;
        outline.transform.localScale = new Vector3(1f, 1f, 1f);
        SpriteRenderer outlineSr = outline.AddComponent<SpriteRenderer>();
        outlineSr.sprite = cellSprite;
        outlineSr.color = Color.black;
        outlineSr.sortingOrder = 0;

        // İç kare — gri renkte (hazır blok olduğunu belli et)
        GameObject inner = new GameObject("Inner");
        inner.transform.parent = cellObj.transform;
        inner.transform.localPosition = Vector3.zero;
        inner.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
        SpriteRenderer innerSr = inner.AddComponent<SpriteRenderer>();
        innerSr.sprite = cellSprite;
        innerSr.color = Color.gray;
        innerSr.sortingOrder = 1;

        // Collider ve Layer
        cellObj.AddComponent<BoxCollider2D>();
        cellObj.layer = LayerMask.NameToLayer("Ground");

        // Grid'e kaydet
        grid[x, y] = cellObj;
    }
}