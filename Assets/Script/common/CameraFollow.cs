using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // 따라갈 Player
    [SerializeField] private float smoothSpeed = 8f; // 부드러움 정도

    // 플레이어 이동(FixedUpdate/Update)이 모두 끝난 뒤 카메라가 움직여야 떨림이 없음
    private void LateUpdate()
    {
        if (target == null) return;

        // 2D 카메라는 Z축이 -10이어야 화면이 보입니다
        Vector3 targetPos = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
