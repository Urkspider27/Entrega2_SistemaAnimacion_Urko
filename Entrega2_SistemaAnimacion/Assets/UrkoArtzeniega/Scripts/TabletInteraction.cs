using System.Collections;
using UnityEngine;

public class TabletInteraction : MonoBehaviour
{
    [SerializeField] private Transform manoPoint;
    [SerializeField] private Transform puntoMesa;
    [SerializeField] private Transform puntoSilla;
    [SerializeField] private Vector3 escalaEnMano = new Vector3(0.25f, 0.05f, 0.18f);
    [SerializeField] private float distanciaRecoger = 2.2f;
    [SerializeField] private float tiempoAnim = 1.0f;
    [SerializeField] private float duracionTexting = 23.0f;

    private Animator animator;
    private Transform tablet;
    private Vector3 escalaOriginal;
    private Coroutine rutinaUso;
    private bool cercaTablet;
    private bool cercaMesa;
    private bool cercaSilla;
    private bool tieneTablet;
    private bool ocupada;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        if (tieneTablet && tablet != null && (cercaMesa || cercaSilla))
        {
            Transform destino = cercaMesa ? puntoMesa : puntoSilla;
            if (destino != null)
            {
                StartCoroutine(Dejar(destino));
            }
            return;
        }

        if (ocupada) return;

        bool puedeCoger = tablet != null && (cercaTablet || Vector3.Distance(transform.position, tablet.position) <= distanciaRecoger);

        if (!tieneTablet && puedeCoger)
        {
            StartCoroutine(Coger());
        }
        else if (tieneTablet && tablet != null)
        {
            if (rutinaUso != null) StopCoroutine(rutinaUso);
            rutinaUso = StartCoroutine(UsarEnMano());
        }
    }

    private IEnumerator Coger()
    {
        ocupada = true;
        escalaOriginal = tablet.localScale;
        animator.SetBool("CogerTablet", true);

        yield return new WaitForSeconds(tiempoAnim * 0.6f);

        if (manoPoint != null)
        {
            tablet.SetParent(manoPoint);
            tablet.localPosition = Vector3.zero;
            tablet.localRotation = Quaternion.identity;
            tablet.localScale = escalaEnMano;
            tieneTablet = true;
        }

        yield return new WaitForSeconds(tiempoAnim * 0.4f);

        animator.SetBool("CogerTablet", false);
        ocupada = false;
    }

    private IEnumerator Dejar(Transform destino)
    {
        if (rutinaUso != null)
        {
            StopCoroutine(rutinaUso);
            rutinaUso = null;
        }

        ocupada = true;
        animator.SetBool("UsarTablet", false);
        animator.SetBool("CogerTablet", true);

        yield return new WaitForSeconds(tiempoAnim * 0.8f);

        tablet.SetParent(null);
        tablet.localScale = escalaOriginal;
        tablet.position = destino.position;
        tablet.rotation = destino.rotation;
        tieneTablet = false;

        yield return new WaitForSeconds(tiempoAnim * 0.2f);

        animator.SetBool("CogerTablet", false);
        ocupada = false;
    }

    private IEnumerator UsarEnMano()
    {
        ocupada = true;
        animator.SetBool("UsarTablet", true);

        yield return new WaitForSeconds(duracionTexting);

        animator.SetBool("UsarTablet", false);
        rutinaUso = null;
        ocupada = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        string n = other.gameObject.name.ToLower();
        if (n.Contains("tablet"))
        {
            cercaTablet = true;
            tablet = other.transform;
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