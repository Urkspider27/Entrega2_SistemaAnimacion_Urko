using System.Collections;
using UnityEngine;

public class FallAndGetUp : MonoBehaviour
{
    [SerializeField] private Transform hips;
    [SerializeField] private float tiempoCaidaParaRagdoll = 1.0f;
    [SerializeField] private float duracionLevantarse = 2.5f;

    private CharacterController controller;
    private Animator animator;
    private PlayerLocomotion locomocion;
    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    private float tiempoCayendo;
    private float ultimaY;
    private bool enRagdoll;
    private bool levantando;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        locomocion = GetComponent<PlayerLocomotion>();

        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();

        ActivarRagdoll(false);
        ultimaY = transform.position.y;
    }

    void Update()
    {
        if (enRagdoll || levantando) return;

        bool descendiendo = !controller.isGrounded && transform.position.y < ultimaY;
        ultimaY = transform.position.y;

        if (descendiendo)
        {
            tiempoCayendo += Time.deltaTime;
            if (tiempoCayendo >= tiempoCaidaParaRagdoll)
            {
                StartCoroutine(SecuenciaRagdoll());
            }
        }
        else
        {
            tiempoCayendo = 0f;
        }
    }

    private void ActivarRagdoll(bool activar)
    {
        animator.enabled = !activar;
        controller.enabled = !activar;
        if (locomocion != null) locomocion.enabled = !activar;

        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !activar;
            if (activar)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col != controller && !col.isTrigger)
            {
                col.enabled = activar;
            }
        }
    }

    private IEnumerator SecuenciaRagdoll()
    {
        enRagdoll = true;
        tiempoCayendo = 0f;
        ActivarRagdoll(true);

        yield return new WaitForSeconds(0.5f);

        Rigidbody hipsRb = hips != null ? hips.GetComponent<Rigidbody>() : ragdollBodies[0];
        float tiempoQuieto = 0f;

        while (tiempoQuieto < 0.5f)
        {
            if (hipsRb.linearVelocity.magnitude < 0.2f)
            {
                tiempoQuieto += Time.deltaTime;
            }
            else
            {
                tiempoQuieto = 0f;
            }
            yield return null;
        }

        enRagdoll = false;
        levantando = true;

        Transform refCuerpo = hips != null ? hips : hipsRb.transform;
        bool bocaArriba = Vector3.Dot(refCuerpo.forward, Vector3.up) > 0f;

        Vector3 posRaiz = refCuerpo.position;
        if (Physics.Raycast(posRaiz + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 2f))
        {
            posRaiz.y = hit.point.y;
        }

        Vector3 dirMirar = bocaArriba ? -refCuerpo.up : refCuerpo.up;
        dirMirar.y = 0f;
        if (dirMirar.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(dirMirar.normalized);
        }

        transform.position = posRaiz;

        // Comprueba espacio libre despegado del suelo y con lmite de tiempo para no bloquearse
        Vector3 p1 = transform.position + Vector3.up * (controller.radius + 0.2f);
        Vector3 p2 = transform.position + Vector3.up * (controller.height - controller.radius);
        float espera = 0f;
        while (Physics.CheckCapsule(p1, p2, controller.radius * 0.8f) && espera < 1.0f)
        {
            espera += 0.2f;
            yield return new WaitForSeconds(0.2f);
        }

        ActivarRagdoll(false);
        if (hips != null)
        {
            hips.position = transform.position + Vector3.up * 0.9f;
        }

        controller.enabled = false;
        if (locomocion != null) locomocion.enabled = false;

        string param = bocaArriba ? "LevantarseBocaArriba" : "LevantarseBocaAbajo";
        animator.SetBool(param, true);

        yield return new WaitForSeconds(duracionLevantarse);

        animator.SetBool(param, false);
        controller.enabled = true;
        if (locomocion != null) locomocion.enabled = true;
        ultimaY = transform.position.y;
        levantando = false;
    }
}