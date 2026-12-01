using UnityEngine;
using PuzzleMechanics;

public class NewMonoBehaviourScript : PuzzleReceiver
{
    [Header("Moving Object")]
    [Tooltip("The object to move when the connected input is active.")]
    public Transform movingObject;

    [Tooltip("Movement from the starting position, in the object's parent's local space.")]
    public Vector3 activeOffset = new Vector3(0f, 2f, 0f);

    [Min(0.05f)]
    [Tooltip("How many seconds the object takes to move between positions.")]
    public float moveDuration = 1f;

    private Vector3 startingPosition;
    private float progress;
    private bool shouldMove;
    private Rigidbody movingBody;

    private void Awake()
    {
        if (movingObject == null)
            return;

        startingPosition = movingObject.localPosition;
        movingBody = movingObject.GetComponent<Rigidbody>();
    }

    protected override void OnInputsChanged(bool satisfied)
    {
        shouldMove = satisfied;
    }

    private void FixedUpdate()
    {
        if (movingObject == null)
            return;

        float targetProgress = shouldMove ? 1f : 0f;
        progress = Mathf.MoveTowards(progress, targetProgress, Time.fixedDeltaTime / Mathf.Max(0.05f, moveDuration));
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
        Vector3 position = startingPosition + activeOffset * easedProgress;

        if (movingBody != null && movingBody.isKinematic)
        {
            Transform parent = movingObject.parent;
            movingBody.MovePosition(parent != null ? parent.TransformPoint(position) : position);
        }
        else
        {
            movingObject.localPosition = position;
        }
    }
}
