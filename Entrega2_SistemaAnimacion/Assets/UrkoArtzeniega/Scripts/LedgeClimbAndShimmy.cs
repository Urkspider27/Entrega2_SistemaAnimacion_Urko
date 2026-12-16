using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class LedgeClimbAndShimmy : MonoBehaviour
{
    [SerializeField] private float velShimmy = 2.2f;
    [SerializeField] private float distanciaBorde = -0.35f;
    [SerializeField] private float ajusteAltura = 2.5f;
    [SerializeField] private float margenBordeX = 0.35f;
    [SerializeField] private float tiempoSubida = 1.1f;
    [SerializeField] private float avanceArribaZ = 1.0f;
    [SerializeField] private KeyCode teclaSoltar = KeyCode.Space;

    private CharacterController controller;
    private Animator animator;
    private PlayerLocomotion locomocion;

    private bool cercaCornisa;
    private bool colgado;
    private bool subiendo;
    private Collider colCornisa;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        locomocion = GetComponent<PlayerLocomotion>();
    }

    void Update()
    {
        if (subiendo) return;

        if (!colgado)
        {
            if (cercaCornisa && !controller.isGrounded && Input.GetKeyDown(KeyCode.F))
            {
                Agarrar();
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            StartCoroutine(EscalarCornisa());
            return;
        }

        if (Input.GetKeyDown(teclaSoltar))
        {
            Soltar();
            return;
        }

        float dir = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(dir) > 0.01f)
        {
            float paso = -dir * velShimmy * Time.deltaTime;
            Vector3 destino = transform.position + Vector3.right * paso;

            if (colCornisa != null)
            {
                Bounds b = colCornisa.bounds;
                destino.x = Mathf.Clamp(destino.x, b.min.x + margenBordeX, b.max.x - margenBordeX);
            }

            transform.position = destino;
        }

        animator.SetFloat("DireccionShimmy", dir);
    }

    private void Agarrar()
    {
        colgado = true;
        if (locomocion != null) locomocion.enabled = false;

        if (colCornisa != null)
        {
            Bounds bordes = colCornisa.bounds;
            float zPos = transform.position.z < bordes.center.z
                ? bordes.min.z - distanciaBorde
                : bordes.max.z + distanciaBorde;
            float yPos = bordes.max.y - ajusteAltura;

            controller.enabled = false;
            transform.position = new Vector3(transform.position.x, yPos, zPos);
            controller.enabled = true;

            Vector3 mirarHacia = new Vector3(0f, 0f, bordes.center.z - transform.position.z);
            if (mirarHacia.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(mirarHacia.normalized);
            }
        }

        animator.SetBool("EscalarCornisa", false);
        animator.SetBool("Colgado", true);
        animator.SetFloat("DireccionShimmy", 0f);
    }

    private IEnumerator EscalarCornisa()
    {
        subiendo = true;
        colgado = false;

        animator.SetFloat("DireccionShimmy", 0f);
        animator.SetBool("EscalarCornisa", true);
        animator.SetBool("Colgado", false);

        yield return new WaitForSeconds(tiempoSubida);

        if (colCornisa != null)
        {
            Bounds bordes = colCornisa.bounds;
            float dirZ = transform.position.z < bordes.center.z ? 1f : -1f;
            float zArriba = transform.position.z + dirZ * avanceArribaZ;

            controller.enabled = false;
            transform.position = new Vector3(transform.position.x, bordes.max.y + 0.1f, zArriba);
            controller.enabled = true;
        }

        animator.SetBool("EscalarCornisa", false);
        subiendo = false;

        if (locomocion != null) locomocion.enabled = true;
    }

    private void Soltar()
    {
        colgado = false;
        animator.SetBool("EscalarCornisa", false);
        animator.SetBool("Colgado", false);
        animator.SetFloat("DireccionShimmy", 0f);

        if (locomocion != null) locomocion.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger) return;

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
            if (!colgado) colCornisa = null;
        }
    }
}