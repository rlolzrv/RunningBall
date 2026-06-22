using System.Collections;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField]
    private GameController gameController; // IsGameStart가 true일 때 움직임

    // x축 이동
    private float moveWidthX = 1.5f;
    private float moveTimeX = 0.1f;
    private bool isMoveX = false;

    // y축 이동
    private float originY = 0.55f;
    private float gravity = -9.81f;
    private float moveTimeY = 0.3f;
    private bool isJump = false;

    // z축 이동
    [SerializeField]
    private float moveSpeed = 20.0f;
    private float rotateSpeed = 300.0f;
    private float limitY = -1.0f;
    private Rigidbody rd;

    private void Awake()
    {
        rd = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        // 현재 상태가 게임 시작이 아니면 Update()를 실행하지 않음
        if (gameController.IsGameStart == false) return;

        transform.position += Vector3.forward * moveSpeed * Time.deltaTime;
        transform.Rotate(Vector3.right * rotateSpeed * Time.deltaTime);

        if(transform.position.y < limitY)
        {
            Debug.Log("Game Over");
        }
    }

    public void MoveToX(int x)
    {
        // ���� X�� �̵� ������ �̵� �Ұ���
        if (isMoveX == true) return;

        if(x>0 && transform.position.x < moveWidthX)
        {
            StartCoroutine(OnMoveToX(x));
        }
        else if(x<0 && transform.position.x > -moveWidthX)
        {
            StartCoroutine(OnMoveToX(x));
        }
    }

    public void MoveToY()
    {
        // ���� ���� ������ ���� �Ұ���
        if(isJump == true) return;

        StartCoroutine(OnMoveToY());
    }

    private IEnumerator OnMoveToX(int direction)
    {
        float current = 0;
        float percent = 0;
        float start = transform.position.x;
        float end = transform.position.x + direction * moveWidthX;

        isMoveX = true;

        while(percent < 1)
        {
            current += Time.deltaTime;
            percent = current / moveTimeX;

            float x = Mathf.Lerp(start, end, percent);
            transform.position = new Vector3(x, transform.position.y, transform.position.z);

            yield return null;
        }

        isMoveX = false;
    }

    private IEnumerator OnMoveToY()
    {
        float current = 0;
        float percent = 0;
        float v0 = -gravity; // y ������ �ʱ� �ӵ�

        isJump = true;
        GetComponent<Rigidbody>().useGravity = false;

        while(percent < 1)
        {
            current += Time.deltaTime;
            percent = current / moveTimeY;

            // �ð� ����� ���� ������Ʈ�� y ��ġ�� �ٲ�
            // ������ � = ������ġ + �ʱ�ӵ� * �ð� + �߷� * �ð�����
            float y = originY + (v0 * percent) + (gravity * percent * percent);
            transform.position = new Vector3(transform.position.x, y, transform.position.z);

            yield return null;
        }

        isJump = false;
        GetComponent<Rigidbody>().useGravity = true;
    }
}
