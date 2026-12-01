using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyChaseVelocity : MonoBehaviour
{
    private Rigidbody rigidBody;
    private Transform target;
    public float maxSpeed;
    public float maxSteering;
    public float threshold_One;
    public float targetHeight;

    public float stopChaseDelay = 5f;

    private float chaseTimer = 0f;
    private bool isChasing = false;

    void Start()
    {
        if (rigidBody == null)
        {
            rigidBody = GetComponent<Rigidbody>();
        }
    }

    void Update()
    {
        StateMachine();
    }

    void FixedUpdate()
    {
        target = GetTargetPlayerBoat();
        if (target == null)
        {
            isChasing = false;
            chaseTimer = 0f;
        }

        if (isChasing)
        {
            rigidBody.AddForce(SeekBehavior(target.position, maxSpeed, maxSteering), ForceMode.Acceleration);
        }

        LerpHeight();
    }

    private void StateMachine()
    {
        target = GetTargetPlayerBoat();
        if(target == null)
        {
            isChasing = false;
            chaseTimer = 0f;
            return;
        }

        var distance = Vector3.Distance(rigidBody.position, target.position);

        if (threshold_One > distance)
        {
            // Player is close enough
            isChasing = true;
            chaseTimer = 0f;
        }
        else if (isChasing)
        {
            // Player is outside the radius
            chaseTimer += Time.deltaTime;

            if (chaseTimer >= stopChaseDelay)
            {
                isChasing = false;
                rigidBody.linearVelocity = Vector3.zero;
            }
        }

    }

    private Vector3 SeekBehavior(Vector3 targetPos, float maxSpeed, float maxSteering)
    {
        var desiredVelocity = -(rigidBody.position - targetPos).normalized * maxSpeed;
        var steering = desiredVelocity - rigidBody.linearVelocity;
        steering = Vector3.ClampMagnitude(steering, maxSteering);

        Debug.DrawRay(transform.position, desiredVelocity, Color.yellow);
        Debug.DrawRay(transform.position + rigidBody.linearVelocity, steering, Color.green);
        Debug.DrawRay(transform.position, rigidBody.linearVelocity, Color.teal);

        //if (rigidBody.linearVelocity.magnitude > 1)
        //{
        //    steering = Vector3.ProjectOnPlane(steering, rigidBody.linearVelocity.normalized);
        //}
        
        steering.y = 0;

        return steering;
    }

    private void LerpHeight()
    {
        var pos = rigidBody.position;
        pos.y = targetHeight;
        rigidBody.position = pos;
    }

    public Transform GetTargetPlayerBoat()
    {
        if (PlayerManagerServiceLocator.Instance == null) return null;

        if (!PlayerManagerServiceLocator.Instance.TryGet(out var playerManager)) return null;

        var boat = playerManager.GetBoatPlayer;

        if (boat == null) return null;

        return boat.transform;
    }
}

//desired_velocity = normalize (position - target) * max_speed
//steering = desired_velocity - velocity
