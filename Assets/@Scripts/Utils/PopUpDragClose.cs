using UnityEngine;
using UnityEngine.EventSystems;

// Popup화면 드래그로 종료하기 위해 사용
public class PopUpDragClose : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;
    private float threshold = 800f; // 드래그 종료 감지 거리
    private bool isDragging = false;

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = transform.position;
        isDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 드래그 방향 따라 이동 (X축 기준)
        transform.position += new Vector3(eventData.delta.x, 0, 0);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float distance = transform.position.x - startPosition.x;

        // 일정 거리 이상 드래그하면 팝업 종료
        if (Mathf.Abs(distance) > threshold)
        {
            // 원래 위치로 되돌리기
            transform.position = startPosition;
            ClosePopup();
        }
        else
        {
            // 원래 위치로 되돌리기
            transform.position = startPosition;
        }

        isDragging = false;
    }

    private void ClosePopup()
    {
        // 팝업 비활성화 또는 애니메이션 후 제거
        gameObject.SetActive(false);
    }
}