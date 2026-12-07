
using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public enum CharacterType { Bob, Patrick }

    public CharacterType characterType;

    public float moveSpeed = 5f;
    public float jumpForce = 50f;
    public float crawlSpeed = 2f;

    public KeyCode leftKey;
    public KeyCode rightKey;
    public KeyCode jumpKey;
    public KeyCode crouchKey;

    public KeyCode ultimateKey = KeyCode.E;
    public float attackDuration = 0.7f;

    public float tempoMinimo = 3f;
    public float tempoMaximo = 6f;

    [Header("Textos do Tutorial")]
    public GameObject movementTutorialText;
    public GameObject attackTutorialText;

    private bool hasMoved = false;
    private bool hasAttacked = false;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    private float horizontal;

    private bool isDead;
    private bool controlsLocked;
    private bool isAttacking;
    private float attackTimer;

    public bool IsAttacking
    {
        get { return isAttacking; }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (characterType == CharacterType.Bob)
            ultimateKey = KeyCode.Space;
        else if (characterType == CharacterType.Patrick)
            ultimateKey = KeyCode.RightShift;

        if (attackTutorialText != null)
            attackTutorialText.SetActive(false);

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetBool("IsGrounded", false);
            animator.SetBool("IsCrouching", false);
            animator.SetBool("IsCrawling", false);
        }

        if (characterType == CharacterType.Bob)
            StartCoroutine(PiscarAutomaticamente());
    }

    void Update()
    {
        if (isDead || controlsLocked)
            return;

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0)
                isAttacking = false;
        }

        if (Input.GetKeyDown(ultimateKey) && !isAttacking)
            Atacar();

        horizontal = 0f;

        if (Input.GetKey(leftKey))
            horizontal = -1f;

        if (Input.GetKey(rightKey))
            horizontal = 1f;

        // Detecta o primeiro movimento de cada personagem
        if (!hasMoved && Mathf.Abs(horizontal) > 0.1f)
        {
            hasMoved = true;

            if (movementTutorialText != null)
                movementTutorialText.SetActive(false);

            if (!hasAttacked && attackTutorialText != null)
                attackTutorialText.SetActive(true);
        }

        bool agachando = Input.GetKey(crouchKey) && isGrounded;
        bool rastejando = agachando && Mathf.Abs(horizontal) > 0.1f;

        float velocidadeAtual = agachando ? crawlSpeed : moveSpeed;

        rb.velocity = new Vector2(
            horizontal * velocidadeAtual,
            rb.velocity.y
        );

        if (horizontal < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
        else if (horizontal > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }

        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                agachando ? 0f : Mathf.Abs(horizontal)
            );

            animator.SetBool("IsGrounded", isGrounded);
            animator.SetBool("IsCrouching", agachando);
            animator.SetBool("IsCrawling", rastejando);
        }

        if (!agachando && Input.GetKeyDown(jumpKey) && isGrounded)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                jumpForce
            );

            isGrounded = false;

            if (animator != null)
                animator.SetBool("IsGrounded", false);
        }
    }

    private void Atacar()
    {
        isAttacking = true;
        attackTimer = attackDuration;

        // Esconde a instrução após o primeiro ataque
        if (!hasAttacked)
        {
            hasAttacked = true;

            if (attackTutorialText != null)
                attackTutorialText.SetActive(false);
        }

        if (animator != null)
            animator.SetTrigger("Ultimate");
    }

    public void LockControls()
    {
        controlsLocked = true;
        horizontal = 0f;
        isAttacking = false;

        if (rb != null)
            rb.velocity = Vector2.zero;
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;
        isAttacking = false;
        horizontal = 0f;

        if (rb != null)
            rb.velocity = Vector2.zero;

        if (GameManager.Instance != null)
            GameManager.Instance.FreezeOtherPlayer(this);

        if (animator != null)
        {
            animator.speed = 1f;
            animator.SetBool("Dead", true);
            StartCoroutine(AguardarAnimacaoMorte());
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowDefeatPanel();
        }
    }

    private IEnumerator AguardarAnimacaoMorte()
    {
        string estadoMorte = characterType == CharacterType.Bob
            ? "bobanimation_dead"
            : "patrickanimation_dead";

        yield return null;

        while (!animator.GetCurrentAnimatorStateInfo(0)
            .IsName(estadoMorte))
        {
            yield return null;
        }

        while (animator.GetCurrentAnimatorStateInfo(0)
            .IsName(estadoMorte) &&
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        if (GameManager.Instance != null)
            GameManager.Instance.ShowDefeatPanel();
    }

    private IEnumerator PiscarAutomaticamente()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(tempoMinimo, tempoMaximo)
            );

            if (!isDead &&
                !controlsLocked &&
                !isAttacking &&
                animator != null &&
                Mathf.Abs(horizontal) < 0.1f &&
                animator.GetCurrentAnimatorStateInfo(0)
                    .IsName("bob_idle"))
            {
                animator.SetTrigger("Blink");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (animator != null)
                animator.SetBool("IsGrounded", true);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

            if (animator != null)
                animator.SetBool("IsGrounded", true);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;

            if (animator != null)
                animator.SetBool("IsGrounded", false);
        }
    }
}
