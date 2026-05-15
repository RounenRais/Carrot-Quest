using UnityEngine;

public class RotatePlayer : MonoBehaviour
{
    public KeyCode rotateKey = KeyCode.R;
    public LayerMask groundLayer;
    public ShapeShifter shifter;

    private int rotationStep = 0; // 0, 1, 2, 3 (her step 90°)

    void Update()
    {
        if (Input.GetKeyDown(rotateKey))
        {
            TryRotate();
        }
    }

    void TryRotate()
    {
        GameObject activeShape = GetActiveShape();
        if (activeShape == null) return;

        BlockBuilder builder = activeShape.GetComponent<BlockBuilder>();
        if (builder == null) return;

        int maxRotations = builder.GetMaxRotations();

        if (maxRotations <= 1)
        {
            Debug.Log("Bu şekil dönmüyor");
            return;
        }

        rotationStep = (rotationStep + 1) % maxRotations;
        transform.rotation = Quaternion.Euler(0, 0, -90 * rotationStep);

        // I şekli ise yukarı kaldır
        if (builder.pieceType == BlockBuilder.PieceType.I)
        {
            // Dikey hale gelirken yukarı it
            if (rotationStep == 0 || rotationStep == 2)
            {
                transform.position += new Vector3(0, 1.5f, 0);
            }
        }
    }

    GameObject GetActiveShape()
    {
        // shifter'dan aktif shape'i bul
        if (shifter.shape1 != null && shifter.shape1.activeSelf) return shifter.shape1;
        if (shifter.shape2 != null && shifter.shape2.activeSelf) return shifter.shape2;
        if (shifter.shape3 != null && shifter.shape3.activeSelf) return shifter.shape3;
        return null;
    }

    //void FixOverlap()
    //{
    //    Debug.Log("FixOverlap başladı");

    //    for (int attempt = 0; attempt < 3; attempt++)
    //    {
    //        bool foundOverlap = false;
    //        Collider2D[] myColliders = GetComponentsInChildren<Collider2D>();

    //        foreach (Collider2D col in myColliders)
    //        {
    //            ContactFilter2D filter = new ContactFilter2D();
    //            filter.SetLayerMask(groundLayer);
    //            filter.useLayerMask = true;
    //            filter.useTriggers = false;

    //            Collider2D[] overlaps = new Collider2D[10];
    //            int count = Physics2D.OverlapCollider(col, filter, overlaps);

    //            for (int i = 0; i < count; i++)
    //            {
    //                // Kendi parçamı atla
    //                if (overlaps[i].transform.IsChildOf(transform)) continue;

    //                ColliderDistance2D dist = Physics2D.Distance(col, overlaps[i]);
    //                if (dist.isOverlapped)
    //                {
    //                    transform.position += (Vector3)(dist.normal * -dist.distance);
    //                    foundOverlap = true;
    //                    Debug.Log("Çakışma düzeltildi: " + overlaps[i].name);
    //                }
    //            }
    //        }

    //        if (!foundOverlap) break;
    //    }
    //}

    // Şekil değişince rotasyonu sıfırla
    public void ResetRotation()
    {
        rotationStep = 0;
        transform.rotation = Quaternion.identity;
    }
}