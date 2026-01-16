using UnityEngine;

public class InWaterWorld : MonoBehaviour
{
    public GameObject waterMask;
    private bool isWater = false;

    private void Start() { waterMask.SetActive(false); }

    private void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) { SetWaterState(true); } }

    private void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) { SetWaterState(false); } }

    private void SetWaterState(bool inWater)
    {
        isWater = inWater;
        waterMask.SetActive(inWater);
    }
}
