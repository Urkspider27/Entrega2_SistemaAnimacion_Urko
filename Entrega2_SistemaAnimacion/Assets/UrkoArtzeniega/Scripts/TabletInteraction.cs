using System.Collections;
using UnityEngine;

public class TabletInteraction : MonoBehaviour
{
    [SerializeField] private KeyCode tecla = KeyCode.E;
    [SerializeField] private Transform manoPoint;
    [SerializeField] private Transform puntoMesa;
    [SerializeField] private Transform puntoSilla;
    [SerializeField] private Vector3 escalaEnMano = new Vector3(0.6f, 0.15f, 0.45f);
    [SerializeField] private float distanciaRecoger = 2.2f;
    [SerializeField] private float tiempoAnim = 1.0f;

    private Animator animator;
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
    }

    void Update()
    {
        if (ocupada || !Input.GetKeyDown(tecla)) return;

        bool puedeCoger = tablet != null && (cercaTablet || Vector3.Distance(transform.position, tablet.position) <= distanciaRecoger);

        if (!tieneTablet && puedeCoger)
        {
            StartCoroutine(Coger());
        }
        else if (tieneTablet && tablet != null)
        {
            if (cercaMesa && puntoMesa != null)
            {
                Dejar(puntoMesa);
            }
            else if (cercaSilla && puntoSilla != null)
            {
                Dejar(puntoSilla);
            }
            else
            {
                StartCoroutine(UsarEnMano());
            }
        }
    }

    private IEnumerator Coger()
    {
        ocupada = true;
        escalaOriginal = tablet.localScale;
        animator.SetBool("CogerTablet", true);

        yield return new WaitForSeconds(tiempoAnim * 0.4f);

        if (manoPoint != null)
        {
            tablet.SetParent(manoPoint);
            tablet.localPosition = Vector3.zero;
            tablet.localRotation = Quaternion.identity;
            tablet.localScale = escalaEnMano;
            tieneTablet = true;
        }

        yield return new WaitForSeconds(tiempoAnim * 0.6f);

        animator.SetBool("CogerTablet", false);
        ocupada = false;
    }

    private void Dejar(Transform destino)
    {
        tablet.SetParent(null);
        tablet.localScale = escalaOriginal;
        tablet.position = destino.position;
        tablet.rotation = destino.rotation;
        tieneTablet = false;
        animator.SetBool("UsarTablet", false);
    }

    private IEnumerator UsarEnMano()
    {
        ocupada = true;
        animator.SetBool("UsarTablet", true);

        yield return new WaitForSeconds(tiempoAnim);

        animator.SetBool("UsarTablet", false);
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