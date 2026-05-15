using UnityEngine;

public class ShapeShifter : MonoBehaviour
{
    public GameObject shape1;
    public GameObject shape2;
    public GameObject shape3;

    public int currentIndex = 1;

    void Start()
    {
        // Hepsini kapat
        if (shape1 != null) shape1.SetActive(false);
        if (shape2 != null) shape2.SetActive(false);
        if (shape3 != null) shape3.SetActive(false);

        // Ýlkini aç
        if (shape1 != null) shape1.SetActive(true);
        currentIndex = 1;

        Debug.Log("Baþladý, aktif: shape1");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("--- BAÞLADI ---");
            Debug.Log("E basýldý! Þu an: " + currentIndex);

            try
            {
                NextShape();
                Debug.Log("NextShape bitti");
            }
            catch (System.Exception ex)
            {
                Debug.LogError("HATA NextShape'te: " + ex.Message);
            }

            try
            {
                RotatePlayer rotate = GetComponent<RotatePlayer>();
                if (rotate != null)
                {
                    rotate.ResetRotation();
                    Debug.Log("ResetRotation çaðrýldý");
                }
                else
                {
                    Debug.Log("RotatePlayer YOK!");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError("HATA ResetRotation'da: " + ex.Message);
            }

            Debug.Log("--- BÝTTÝ ---");
        }
    }
    void NextShape()
    {
        // Hepsini kapat
        if (shape1 != null) shape1.SetActive(false);
        if (shape2 != null) shape2.SetActive(false);
        if (shape3 != null) shape3.SetActive(false);

        // Sýradakini bul
        if (currentIndex == 1)
        {
            if (shape2 != null)
            {
                shape2.SetActive(true);
                currentIndex = 2;
                Debug.Log("Aktif: shape2");
            }
            else if (shape3 != null)
            {
                shape3.SetActive(true);
                currentIndex = 3;
                Debug.Log("Aktif: shape3");
            }
            else
            {
                // Sadece shape1 var, onda kal
                shape1.SetActive(true);
                Debug.Log("Tek þekil var, shape1'de kaldý");
            }
        }
        else if (currentIndex == 2)
        {
            if (shape3 != null)
            {
                shape3.SetActive(true);
                currentIndex = 3;
                Debug.Log("Aktif: shape3");
            }
            else
            {
                shape1.SetActive(true);
                currentIndex = 1;
                Debug.Log("Aktif: shape1 (baþa döndü)");
            }
        }
        else if (currentIndex == 3)
        {
            shape1.SetActive(true);
            currentIndex = 1;
            Debug.Log("Aktif: shape1 (baþa döndü)");
        }
    }
}