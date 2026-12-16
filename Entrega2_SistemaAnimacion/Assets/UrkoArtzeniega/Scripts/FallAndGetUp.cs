using System.Collections;
using UnityEngine;

public class FallAndGetUp : MonoBehaviour
{
    [SerializeField] private float alturaMinimaCaida = 4.5f;
    [SerializeField] private float duracionLevantarse = 2.5f;

    private CharacterController controller;
    private Animator animator;
    private PlayerLocomotion locomocion;

    private bool estabaEnAire;
    private float alturaMaxima;
    private bool levantando;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        locomocion = GetComponent<PlayerLocomotion>();
    }

    void Update()
    {
        if (levantando) return;

        if (!controller.isGrounded)
        {
            if (!estabaEnAire)
            {
                estabaEnAire = true;
                alturaMaxima = transform.position.y;
            }
            else if (transform.position.y > alturaMaxima)
            {
                alturaMaxima = transform.position.y;
            }
        }
        else if (estabaEnAire)
        {
            estabaEnAire = false;
            float distanciaCaida = alturaMaxima - transform.position.y;

            if (distanciaCaida >= alturaMinimaCaida)
            {
                StartCoroutine(Levantarse());
            }
        }
    }

    private IEnumerator Levantarse()
    {
        levantando = true;
        if (locomocion != null) locomocion.enabled = false;

        animator.SetBool("Levantarse", true);

        yield return new WaitForSeconds(duracionLevantarse);

        animator.SetBool("Levantarse", false);

        if (locomocion != null) locomocion.enabled = true;
        levantando = false;
    }
}