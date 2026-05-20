using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Vector3 lookOffset = new Vector3(0, 1.4f, 0);
    public float focusDistance = 5f;
    public float focusHeight = 2.2f;
    public float followSmoothTime = .08f;
    public float rotationSmoothSpeed = 12f;
    public float audioListenerCheckInterval = .5f;

    private Transform player;
    private Transform opponent;
    private Vector3 followVelocity;
    private AudioListener audioListener;
    private float nextAudioListenerCheckTime;

    private void Awake()
    {
        audioListener = GetComponent<AudioListener>();
        if (audioListener == null)
            audioListener = gameObject.AddComponent<AudioListener>();
    }

    private void Start()
    {
        BindLocalPlayerIfNeeded();
        EnsureSingleAudioListener();
    }

    private void LateUpdate()
    {
        if (Time.unscaledTime >= nextAudioListenerCheckTime)
            EnsureSingleAudioListener();

        BindLocalPlayerIfNeeded();
        if (player == null)
            return;

        if (opponent == null)
            FindOpponent();

        Vector3 focusDirection = GetCameraDirection();
        Vector3 targetPosition = player.position - focusDirection * focusDistance + Vector3.up * focusHeight;
        Vector3 targetLookPosition = GetLookPosition();
        Quaternion targetRotation = Quaternion.LookRotation(targetLookPosition - targetPosition, Vector3.up);

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref followVelocity, followSmoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
    }

    public void SetOpponent(Transform target)
    {
        opponent = target;
    }

    private void BindLocalPlayerIfNeeded()
    {
        if (player != null)
            return;

        GameObject localPlayer = GameObject.Find("local player");
        if (localPlayer != null)
            player = localPlayer.transform;
    }

    private Vector3 GetCameraDirection()
    {
        if (opponent == null)
            return player.forward;

        Vector3 toOpponent = opponent.position - player.position;
        toOpponent.y = 0f;
        if (toOpponent.sqrMagnitude < .01f)
            return player.forward;

        return toOpponent.normalized;
    }

    private Vector3 GetLookPosition()
    {
        if (opponent == null)
            return player.position + lookOffset;

        return ((player.position + opponent.position) * .5f) + lookOffset;
    }

    private void FindOpponent()
    {
        GameObject opponentObject = GameObject.Find("opponent");
        if (opponentObject != null)
            opponent = opponentObject.transform;
    }

    private void EnsureSingleAudioListener()
    {
        nextAudioListenerCheckTime = Time.unscaledTime + audioListenerCheckInterval;

        if (audioListener == null)
            audioListener = GetComponent<AudioListener>();
        if (audioListener == null)
            audioListener = gameObject.AddComponent<AudioListener>();

        audioListener.enabled = true;

        AudioListener[] listeners = FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude);
        foreach (AudioListener listener in listeners)
        {
            if (listener != audioListener)
                listener.enabled = false;
        }
    }
}
