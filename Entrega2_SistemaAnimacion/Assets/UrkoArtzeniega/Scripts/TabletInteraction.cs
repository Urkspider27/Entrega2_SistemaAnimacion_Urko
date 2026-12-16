using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class TabletInteraction : MonoBehaviour
{
    [SerializeField] private Transform manoPoint;
    [SerializeField] private Transform puntoMesa;
    [SerializeField] private Transform puntoSilla;
    [SerializeField] private Transform gripPoint;
    [SerializeField] private MultiAimConstraint headAim;
    [SerializeField] private TwoBoneIKConstraint rightArmIK;
    [SerializeField] private Transform handTarget;
    [SerializeField] private Vector3 escalaEnMano = new Vector3(0.25f, 0.05f, 0.18f);
    [SerializeField] private float distanciaRecoger = 2.2f;
    [SerializeField] private float tiempoAnim = 1.0f;

    private Animator animator;
    private Collider tabletCol;
    private Transform tablet;
    private Vector3 escalaOriginal;
    private bool cercaTablet;
    private bool cercaMesa;
    private bool cercaSilla;
    private bool tieneTablet;
    private bool ocupada;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (headAim != null) headAim.weight = 0f;
        if (rightArmIK != null) rightArmIK.weight = 0f;
    }

    void Update()
    {
        if (headAim != null)
        {
            bool enIdleConTablet = tieneTablet && !ocupada && animator.GetFloat("Speed") < 0.1f;
            float objetivoCabeza = enIdleConTablet ? 1f : 0f;
            headAim.weight = Mathf.MoveTowards(headAim.weight, objetivoCabeza, Time.deltaTime * 5f);
        }

        if (ocupada || !Input.GetKeyDown(KeyCode.E)) return;

        bool puedeCoger = tablet != null && (cercaTablet || Vector3.Distance(transform.position, tablet.position) <= distanciaRecoger);

        if (!tieneTablet && puedeCoger)
        {
            StartCoroutine(Coger());
        }
        else if (tieneTablet && tablet != null && (cercaMesa || cercaSilla))
        {
            Transform destino = cercaMesa ? puntoMesa : puntoSilla;
            if (destino != null)
            {
                StartCoroutine(Dejar(destino));
            }
        }
    }

    private IEnumerator Coger()
    {
        ocupada = true;
        escalaOriginal = tablet.localScale;
        animator.SetBool("CogerTablet", true);

        float t = 0f;
        float duracionIda = tiempoAnim * 0.55f;
        while (t < duracionIda)
        {
            t += Time.deltaTime;
            float progreso = Mathf.Clamp01(t / duracionIda);
            if (rightArmIK != null) rightArmIK.weight = progreso;
            if (handTarget != null)
            {
                Transform objetivo = gripPoint != null ? gripPoint : tablet;
                handTarget.position = objetivo.position;
                handTarget.rotation = objetivo.rotation;
            }
            yield return null;
        }

        if (tabletCol != null) tabletCol.enabled = false;

        if (manoPoint != null)
        {
            tablet.SetParent(manoPoint);
            tablet.localPosition = Vector3.zero;
            tablet.localRotation = Quaternion.identity;
            tablet.localScale = escalaEnMano;
            tieneTablet = true;
            animator.SetBool("TieneTablet", true);
        }

        float duracionVuelta = tiempoAnim * 0.45f;
        t = 0f;
        while (t < duracionVuelta)
        {
            t += Time.deltaTime;
            if (rightArmIK != null) rightArmIK.weight = 1f - Mathf.Clamp01(t / duracionVuelta);
            yield return null;
        }

        if (rightArmIK != null) rightArmIK.weight = 0f;
        animator.SetBool("CogerTablet", false);
        ocupada = false;
    }

    private IEnumerator Dejar(Transform destino)
    {
        ocupada = true;
        animator.SetBool("TieneTablet", false);
        animator.SetBool("CogerTablet", true);

        float t = 0f;
        float duracionIda = tiempoAnim * 0.65f;
        while (t < duracionIda)
        {
            t += Time.deltaTime;
            float progreso = Mathf.Clamp01(t / duracionIda);
            if (rightArmIK != null) rightArmIK.weight = progreso;
            if (handTarget != null)
            {
                handTarget.position = destino.position;
                handTarget.rotation = destino.rotation;
            }
            yield return null;
        }

        tablet.SetParent(null);
        tablet.localScale = escalaOriginal;
        tablet.position = destino.position;
        tablet.rotation = destino.rotation;
        if (tabletCol != null) tabletCol.enabled = true;
        tieneTablet = false;

        float duracionVuelta = tiempoAnim * 0.35f;
        t = 0f;
        while (t < duracionVuelta)
        {
            t += Time.deltaTime;
            if (rightArmIK != null) rightArmIK.weight = 1f - Mathf.Clamp01(t / duracionVuelta);
            yield return null;
        }

        if (rightArmIK != null) rightArmIK.weight = 0f;
        animator.SetBool("CogerTablet", false);
        ocupada = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        string n = other.gameObject.name.ToLower();
        if (n.Contains("tablet"))
        {
            cercaTablet = true;
            tablet = other.transform;
            tabletCol = other;
        }
        else if (n.Contains("mesa"))
        {
            cercaMesa = true;
        }
        else if (n.Contains("silla"))
        {
            cercaSilla = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        string n = other.gameObject.name.ToLower();
        if (n.Contains("tablet")) cercaTablet = false;
        else if (n.Contains("mesa")) cercaMesa = false;
        else if (n.Contains("silla")) cercaSilla = false;
    }
}