using UnityEngine;

public class CargaMagica : MonoBehaviour
{
    private Material material;
    private Rigidbody rb;
    private float carga = 0f;

    void Start()
    {
        material = GetComponent<Renderer>().material;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (rb.isKinematic && carga < 1)
        {
            carga += Time.deltaTime * 0.5f;
            carga = Mathf.Clamp01(carga);

            material.SetFloat("_Carga", carga);
        }
    }

    void OnDestroy()
    {
        Destroy(material);
    }
}