
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float speed = 2f;
    public float distance = 2f;

    [Header("Limites Personalizados")]
    public bool usarLimitesPersonalizados = false;
    public float limiteEsquerdo;
    public float limiteDireito;

    private float startX;
    private bool movingRight = true;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startX = transform.position.x;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            spriteRenderer.flipX = false;
    }

    void Update()
    {
        float minimo = usarLimitesPersonalizados
            ? limiteEsquerdo
            : startX - distance;

        float maximo = usarLimitesPersonalizados
            ? limiteDireito
            : startX + distance;

        if (limiteDireito <= limiteEsquerdo && usarLimitesPersonalizados)
            return;

        Vector3 destino = transform.position;

        if (movingRight)
        {
            destino.x = maximo;

            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                speed * Time.deltaTime
            );

            if (transform.position.x >= maximo)
            {
                movingRight = false;

                if (spriteRenderer != null)
                    spriteRenderer.flipX = false;
            }
        }
        else
        {
            destino.x = minimo;

            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                speed * Time.deltaTime
            );

            if (transform.position.x <= minimo)
            {
                movingRight = true;

                if (spriteRenderer != null)
                    spriteRenderer.flipX = true;
            }
        }
    }
}
