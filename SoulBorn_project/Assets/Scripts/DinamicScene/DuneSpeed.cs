using UnityEngine;

public class DuneLayerDrift : MonoBehaviour
{
    [SerializeField] float speed = 0.05f;   // unidades por segundo
    [SerializeField] bool moveLeft = true;

    Transform[] pieces;
    float pieceWidth;
    float totalWidth;

    void Start()
    {
        int count = transform.childCount;
        pieces = new Transform[count];
        for (int i = 0; i < count; i++)
            pieces[i] = transform.GetChild(i);

        // largura de uma peça (assume que todas têm o mesmo tamanho)
        pieceWidth = pieces[0].GetComponent<SpriteRenderer>().bounds.size.x;
        totalWidth = pieceWidth * count;
    }

    void Update()
    {
        float dir = moveLeft ? -1f : 1f;
        float move = speed * dir * Time.deltaTime;

        foreach (Transform p in pieces)
        {
            p.position += Vector3.right * move;

            // quando uma peça sai muito para a esquerda, vai para o fim da fila
            if (moveLeft && p.position.x < transform.position.x - pieceWidth)
                p.position += Vector3.right * totalWidth;
            else if (!moveLeft && p.position.x > transform.position.x + totalWidth - pieceWidth)
                p.position -= Vector3.right * totalWidth;
        }
    }
}