using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using CommonUsages = UnityEngine.XR.CommonUsages;

public class MovimientoMagico : MonoBehaviour
{
    public float fuerza = 4f;
    public Transform cabeza;

    private Rigidbody rb;
    private bool pulsado;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        var izquierdo = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        var derecho = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        izquierdo.TryGetFeatureValue(CommonUsages.gripButton, out bool botonIzquierdo);
        derecho.TryGetFeatureValue(CommonUsages.gripButton, out bool botonDerecho);

        bool espacio = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;

        if ((botonIzquierdo && botonDerecho) || espacio)
        {
            if (!pulsado)
            {
                Vector3 direccion = cabeza.forward;
                direccion.y = 0;

                rb.AddForce(direccion.normalized * fuerza, ForceMode.Impulse);

                pulsado = true;
            }
        }
        else
        {
            pulsado = false;
        }
    }
}