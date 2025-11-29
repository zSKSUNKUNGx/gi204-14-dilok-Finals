using UnityEngine;

public abstract class Runner : MonoBehaviour
{
    [SerializeField]
    protected float moveSpeed = 5f;   // ความเร็วในการเคลื่อนที่

    protected int currentLane = 1;    // เริ่มต้นอยู่เลนกลาง (0 = A, 1 = B, 2 = C)

    // ✔ Encapsulation ของ currentLane
    public int CurrentLane
    {
        get => currentLane;
        protected set => currentLane = Mathf.Clamp(value, 0, 2);
    }

    // ✔ Encapsulation ของ moveSpeed
    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0, value); // ไม่ให้เป็นค่าติดลบ
    }

    // ✔ Abstract methods (ต้องให้ PlayerRunner override)
    public abstract void HandleInput();
    public abstract void MoveToLane(Transform[] lanePoints);
}
