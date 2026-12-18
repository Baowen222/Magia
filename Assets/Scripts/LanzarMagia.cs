using UnityEngine;
using UnityEngine.XR;
using Mouse = UnityEngine.InputSystem.Mouse;

public class LanzarMagia : MonoBehaviour
{
    public Rigidbody bolaMagica;
    public Transform puntoDisparo;
    public Transform cabeza;
    public float fuerza = 10f;

    private Rigidbody bola;

    void Update()
    {
        var mando = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        mando.TryGetFeatureValue(CommonUsages.triggerButton, out bool gatillo);

        bool clic = Mouse.current != null && Mouse.current.leftButton.isPressed;

        // Crear la bola
        if ((gatillo || clic) && bola == null)
        {
            Transform origen = puntoDisparo;

            if (!gatillo)
            {
                origen = cabeza;
            }

            bola = Instantiate(bolaMagica, origen);
            bola.transform.localPosition = Vector3.zero;
            bola.transform.localRotation = Quaternion.identity;
            bola.detectCollisions = false;

            // Con raton
            if (!gatillo)
            {
                bola.transform.localPosition = new Vector3(0.2f, -0.15f, 0.6f);
            }
        }

        // Lanzar la bola
        if (!gatillo && !clic && bola != null)
        {
            bola.transform.SetParent(null);
            bola.isKinematic = false;
            bola.detectCollisions = true;

            Physics.IgnoreCollision(bola.GetComponent<Collider>(), GetComponent<Collider>());

            bola.AddForce(bola.transform.forward * fuerza, ForceMode.Impulse);

            Destroy(bola.gameObject, 5f);
            bola = null;
        }
    }
}