using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerLocomotion : MonoBehaviour
{
    public float velocidadAndar = 3.5f;
    public float velocidadCorrer = 7f;
    public float velocidadGiro = 12f;

    public float fuerzaSalto = 7.5f;
    public float tiempoMaxSalto = 0.25f;
    public float impulsoExtraSalto = 10f;
    public float gravedad = -20f;
    public float multiplicadorCaida = 1.6f;

    private CharacterController controller;
    private Animator animator;
    private Transform camara;
    private float velocidadVertical;
    private bool manteniendoSalto;
    private float temporizadorSalto;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        if (Camera.main != null)
        {
            camara = Camera.main.transform;
        }
    }

    void Update()
    {
        bool tocaSuelo = controller.isGrounded;
        if (tocaSuelo && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 direccion = new Vector3(h, 0f, v).normalized;
        if (camara != null && direccion.sqrMagnitude > 0.01f)
        {
            Vector3 adelante = camara.forward;
            Vector3 derecha = camara.right;
            adelante.y = 0f;
            derecha.y = 0f;
            direccion = (adelante.normalized * v + derecha.normalized * h).normalized;
        }

        bool quiereCorrer = Input.GetKey(KeyCode.LeftShift) && direccion.sqrMagnitude > 0.01f;
        float velocidadObjetivo = direccion.sqrMagnitude > 0.01f ? (quiereCorrer ? velocidadCorrer : velocidadAndar) : 0f;

        if (direccion.sqrMagnitude > 0.01f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, velocidadGiro * Time.deltaTime);
        }

        Vector3 movimientoHorizontal = direccion * velocidadObjetivo;

        if (Input.GetKeyDown(KeyCode.Space) && tocaSuelo)
        {
            velocidadVertical = fuerzaSalto;
            manteniendoSalto = true;
            temporizadorSalto = 0f;
            tocaSuelo = false;
            animator.SetTrigger("Jump");
        }

        if (manteniendoSalto && Input.GetKey(KeyCode.Space) && temporizadorSalto < tiempoMaxSalto && velocidadVertical > 0f)
        {
            velocidadVertical += impulsoExtraSalto * Time.deltaTime;
            temporizadorSalto += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.Space) || temporizadorSalto >= tiempoMaxSalto)
        {
            manteniendoSalto = false;
        }

        float gravedadActual = velocidadVertical < 0f ? gravedad * multiplicadorCaida : gravedad;
        velocidadVertical += gravedadActual * Time.deltaTime;

        Vector3 desplazamientoFinal = (movimientoHorizontal + Vector3.up * velocidadVertical) * Time.deltaTime;
        controller.Move(desplazamientoFinal);

        float velocidadRealXZ = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude;
        animator.SetFloat("Speed", velocidadRealXZ);
        animator.SetBool("TocaSuelo", controller.isGrounded);
        animator.SetFloat("VerticalSpeed", velocidadVertical);
    }
}