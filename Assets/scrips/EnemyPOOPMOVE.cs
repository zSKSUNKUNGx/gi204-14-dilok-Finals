using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Lane Movement")]
    public Transform[] lanePoints;        // จุดเลน 3 จุด
    public float moveSpeed = 3f;
    public float changeLaneDelay = 1.5f;

    private int currentLane = 1;
    private float laneTimer;


    [Header("Spawn Obstacle Settings")]
    public GameObject[] obstaclePrefabs;
    public Transform[] spawnPoints;       // จุด spawn 3 จุด
    public Transform[] endPoints;         // จุด end 3 จุด

    public float spawnDelay = 1f;
    public int spawnPerWave = 1;

    [Header("Obstacle Movement Settings")]
    public float obstacleMoveSpeed = 2f;
    public float startScale = 0.2f;
    public float endScale = 1f;
    public float scaleSpeed = 1f;


    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        HandleLaneMovement();
        MoveToLane();
    }

    // ---------------------------------------------------
    //                 ENEMY LANE MOVEMENT
    // ---------------------------------------------------
    void HandleLaneMovement()
    {
        laneTimer += Time.deltaTime;

        if (laneTimer >= changeLaneDelay)
        {
            laneTimer = 0;
            currentLane = Random.Range(0, lanePoints.Length);
        }
    }

    void MoveToLane()
    {
        Vector3 targetPos = lanePoints[currentLane].position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );
    }


    // ---------------------------------------------------
    //               SPAWN OBSTACLE SYSTEM
    // ---------------------------------------------------
    IEnumerator SpawnLoop()
    {
        while (true)
        {
            for (int i = 0; i < spawnPerWave; i++)
                SpawnObstacle();

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnObstacle()
    {
        int lane = currentLane;

        if (obstaclePrefabs.Length == 0) return;

        int prefabID = Random.Range(0, obstaclePrefabs.Length);

        GameObject obj = Instantiate(
            obstaclePrefabs[prefabID],
            spawnPoints[lane].position,
            Quaternion.identity
        );

        // ใส่ movement controller ที่อยู่ในคลาสเดียวกันนี้
        ObstacleMover mover = obj.AddComponent<ObstacleMover>();

        mover.target = endPoints[lane];
        mover.moveSpeed = obstacleMoveSpeed;
        mover.startScale = startScale;
        mover.endScale = endScale;
        mover.scaleSpeed = scaleSpeed;
    }


    // ---------------------------------------------------
    //      NESTED CLASS: MOVE & SCALE OBSTACLE (OK)
    // ---------------------------------------------------
    public class ObstacleMover : MonoBehaviour
    {
        public Transform target;
        public float moveSpeed;
        public float startScale;
        public float endScale;
        public float scaleSpeed;

        private float totalDistance;

        void Start()
        {
            transform.localScale = Vector3.one * startScale;
            totalDistance = Vector3.Distance(transform.position, target.position);
        }

        void Update()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                moveSpeed * Time.deltaTime
            );

            float dist = Vector3.Distance(transform.position, target.position);
            float t = 1 - (dist / totalDistance);

            float scale = Mathf.Lerp(startScale, endScale, t * scaleSpeed);
            transform.localScale = Vector3.one * scale;

            if (dist < 0.05f)
                Destroy(gameObject);
        }
    }
}
