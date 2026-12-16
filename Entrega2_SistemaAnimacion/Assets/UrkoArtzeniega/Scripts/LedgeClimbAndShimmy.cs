using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class LedgeClimbAndShimmy : MonoBehaviour
{
    [SerializeField] private float velShimmy = 2.2f;
    [SerializeField] private float distanciaBorde = -0.35f;
    [SerializeField] private float ajusteAltura = 2.5f;
    [SerializeField] private float margenBordeX = 0.35f;
    [SerializeField] private float tiempoSubida = 1.13f;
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

        controller.enabled = false;
        animator.applyRootMotion = true;

        animator.SetFloat("DireccionShimmy", 0f);
        animator.SetBool("EscalarCornisa", true);
        animator.SetBool("Colgado", false);

        float tiempo = 0f;
        while (tiempo < tiempoSubida)
        {
            tiempo += Time.deltaTime;

            if (colCornisa != null && transform.position.y < colCornisa.bounds.max.y)
            {
                Vector3 pos = transform.position;
                pos.y = Mathf.MoveTowards(pos.y, colCornisa.bounds.max.y, 1.5f * Time.deltaTime);
                transform.position = pos;
            }

            yield return null;
        }

        animator.applyRootMotion = false;
        animator.SetBool("EscalarCornisa", false);

        if (colCornisa != null)
        {
            Vector3 posFinal = transform.position + transform.forward * 0.35f;
            posFinal.y = Mathf.Max(posFinal.y, colCornisa.bounds.max.y + 0.02f);
            transform.position = posFinal;
        }

        controller.enabled = true;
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