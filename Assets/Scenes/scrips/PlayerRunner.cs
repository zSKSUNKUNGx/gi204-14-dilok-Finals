using UnityEngine;

public class PlayerRunner : Runner
{
    public Transform[] lanePoints;  // 0 = Left, 1 = Middle, 2 = Right

    void Update()
    {
        HandleInput();
        MoveToLane(lanePoints);
    }

    public override void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.A))
            CurrentLane--;

        if (Input.GetKeyDown(KeyCode.D))
            CurrentLane++;

        // ป้องกันไม่ให้ค่าออกนอกเลน
        CurrentLane = Mathf.Clamp(CurrentLane, 0, lanePoints.Length - 1);
    }

    public override void MoveToLane(Transform[] lanePoints)
    {
        Vector3 targetPos = lanePoints[CurrentLane].position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );
    }
}
