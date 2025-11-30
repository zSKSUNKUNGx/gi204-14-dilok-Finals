using UnityEngine;
using System.Collections;

public class ObstacleGenerator : MonoBehaviour
{
    [Header("Start Points (3 lanes)")]
    public Transform[] startPoints;   // index 0,1,2

    [Header("End Points (3 lanes)")]
    public Transform[] endPoints;     // index 0,1,2 (จับคู่กับ start อันเดียวกัน)

    [Header("Obstacle Prefab")]
    public GameObject obstaclePrefab;

    [Header("Spawn Settings")]
    public float spawnDelay = 1f;          // หน่วงเวลาก่อน spawn รอบต่อไป
    public int spawnPerWave = 1;           // spawn ทีละกี่อัน (ต่อ 1 รอบ)

    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    [Header("Scale Settings")]
    public float startScale = 0.2f;
    public float endScale = 1.0f;
    public float scaleSpeed = 1f;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // spawn เป็น Wave
            for (int i = 0; i < spawnPerWave; i++)
            {
                SpawnRandomLane();
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnRandomLane()
    {
        if (startPoints.Length != 3 || endPoints.Length != 3)
        {
            Debug.LogError("ต้องมี startPoints = 3 และ endPoints = 3 เท่านั้น!");
            return;
        }

        // สุ่มเลน 0–2
        int lane = Random.Range(0, 3);

        // สร้าง obstacle
        GameObject obj = Instantiate(
            obstaclePrefab,
            startPoints[lane].position,
            Quaternion.identity
        );

        // ใส่ Movement และ Scaling Controller
        MoveAndScale mover = obj.AddComponent<MoveAndScale>();

        mover.target = endPoints[lane];
        mover.moveSpeed = moveSpeed;
        mover.startScale = startScale;
        mover.endScale = endScale;
        mover.scaleSpeed = scaleSpeed;
    }
}


/// <summary>
/// ใช้ควบคุม obstacle เคลื่อน + ขยาย
/// </summary>
public class MoveAndScale : MonoBehaviour
{
    public Transform target;
    public float moveSpeed = 2f;
    public float startScale = 0.2f;
    public float endScale = 1.0f;
    public float scaleSpeed = 1f;

    private float totalDistance;

    void Start()
    {
        transform.localScale = Vector3.one * startScale;
        totalDistance = Vector3.Distance(transform.position, target.position);
    }

    void Update()
    {
        if (target == null) return;

        // เคลื่อน
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // ระยะปัจจุบัน
        float dist = Vector3.Distance(transform.position, target.position);

        // คำนวณเปอร์เซ็นต์
        float t = 1 - (dist / totalDistance);

        // scale ค่อย ๆ ขยาย
        float scale = Mathf.Lerp(startScale, endScale, t * scaleSpeed);
        transform.localScale = Vector3.one * scale;

        // ถ้าถึงปลายทาง
        if (dist < 0.05f)
            Destroy(gameObject);
    }
}
