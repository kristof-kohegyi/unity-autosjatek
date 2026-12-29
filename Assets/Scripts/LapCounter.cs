using TMPro;
using UnityEngine;

public class LapCounter : MonoBehaviour
{
    public int totalLaps = 1, currentLap;
    public TextMeshProUGUI lapCounterText;
    public GameManager gameManager;
    public bool isPlayerCar;
    private bool crossed;
    private Vector3[] checkpoints;
    private int nextCheckpoint;
    private Rigidbody body;

    private void Start()
    {
        var route = FindObjectOfType<WaypointContainer>().waypoints;
        body = GetComponent<Rigidbody>();
        checkpoints = new[] { route[route.Count / 4].position, route[route.Count / 2].position, route[route.Count * 3 / 4].position };
        UpdateDisplay();
    }

    private void FixedUpdate()
    {
        if (!GameManager.Racing || nextCheckpoint >= checkpoints.Length) return;
        Vector3 offset = body.position - checkpoints[nextCheckpoint];
        offset.y = 0f;
        if (offset.sqrMagnitude < 40f * 40f) nextCheckpoint++;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Racing || crossed || !other.CompareTag("LapCounter")) return;
        crossed = true;
        if (nextCheckpoint < checkpoints.Length || body.velocity.x >= 0f) return;
        nextCheckpoint = 0;
        currentLap++;
        UpdateDisplay();
        if (currentLap >= totalLaps) gameManager.RaceFinished(gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("LapCounter")) crossed = false;
    }

    private void UpdateDisplay()
    {
        if (isPlayerCar && lapCounterText) lapCounterText.text = $"Körök: {currentLap}/{totalLaps}";
    }
}
