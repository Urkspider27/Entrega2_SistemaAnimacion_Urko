using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class LedgeClimbAndShimmy : MonoBehaviour
{
    [SerializeField] private float velShimmy = 2.2f;
    [SerializeField] private bool invertirShimmy = true;
    [SerializeField] private float distanciaBorde = -0.35f;
    [SerializeField] private float ajusteAltura = 2.5f;
    [SerializeField] private float margenBordeX = 0.35f;
    [SerializeField] private LayerMask mascaraObstaculos = ~0;
    [SerializeField] private KeyCode teclaSoltar = KeyCode.Space;

    private CharacterController controller;
    private Animator animator;
    private PlayerLocomotion locomocion;

    private bool cercaCornisa;
    private bool colgado;
    private Collider colCornisa;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        locomocion = GetComponent<PlayerLocomotion>();
    }

    void Update()
    {
        if (!colgado)
        {
            if (cercaCornisa && !controller.isGrounded && Input.GetKeyDown(KeyCode.F))
            {
                Agarrar();
            }
            return;
        }

        float dir = Input.GetAxisRaw("Horizontal");
        float signo = invertirShimmy ? -1f : 1f;
        float dirReal = dir * signo;

        if (Mathf.Abs(dir) > 0.01f)
        {
            float paso = dirReal * velShimmy * Time.deltaTime;
            Vector3 destino = transform.position + Vector3.right * paso;

            if (colCornisa != null)
            {
                Bounds b = colCornisa.bounds;
                destino.x = Mathf.Clamp(destino.x, b.min.x + margenBordeX, b.max.x - margenBordeX);
            }

            Vector3 dirMov = new Vector3(destino.x - transform.position.x, 0f, 0f);
            if (dirMov.sqrMagnitude > 0.00001f)
            {
                bool bloqueado = Physics.SphereCast(
                    transform.position + Vector3.up * 0.8f,
                    0.25f,
                    dirMov.normalized,
                    out _,
                    dirMov.magnitude + 0.05f,
                    mascaraObstaculos,
                    QueryTriggerInteraction.Ignore
                );

                if (!bloqueado)
                {
                    transform.position = destino;
                }
            }
        }

        animator.SetFloat("DireccionShimmy", dir);

        if (Input.GetKeyDown(teclaSoltar))
        {
            Soltar();
        }
    }

    private void Agarrar()
    {
        colgado = true;
        if (locomocion != null)
        {
            locomocion.enabled = false;
        }

        if (colCornisa != null)
        {
            Bounds bordes = colCornisa.bounds;
            float zPos = transform.position.z < bordes.center.z
                ? bordes.min.z - distanciaBorde
                : bordes.max.z + distanciaBorde;
            float yPos = bordes.max.y - ajusteAltura;

            transform.position = new Vector3(transform.position.x, yPos, zPos);

            Vector3 mirarHacia = new Vector3(0f, 0f, bordes.center.z - transform.position.z);
            if (mirarHacia.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(mirarHacia.normalized);
            }
        }

        animator.SetBool("Colgado", true);
        animator.SetFloat("DireccionShimmy", 0f);
    }

    private void Soltar()
    {
        colgado = false;
        animator.SetBool("Colgado", false);
        animator.SetFloat("DireccionShimmy", 0f);

        if (locomocion != null)
        {
            locomocion.enabled = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger)
        {
            return;
        }

        if (other.gameObject.name.ToLower().Contains("cornisa"))
        {
            cercaCornisa = true;
            colCornisa = other;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == colCornisa)
        {
            cercaCornisa = false;
            if (!colgado)
            {
                colCornisa = null;
            }
        }
    }
}