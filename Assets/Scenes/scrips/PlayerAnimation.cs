using UnityEngine;

public class PlayerAnimate : MonoBehaviour
{
    public Sprite frame1;   // ภาพเฟรมแรก
    public Sprite frame2;   // ภาพเฟรมสอง
    public float switchTime = 0.15f;

    private SpriteRenderer sr;
    private float timer;
    private bool isFrame1 = true;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = frame1;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= switchTime)
        {
            timer = 0;
            isFrame1 = !isFrame1; // กลับค่า frame1 <-> frame2
            sr.sprite = isFrame1 ? frame1 : frame2;
        }
    }
}
