using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class NavCharController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField]
    private float movementSpeed = 10f;
    [SerializeField]
    private float acceleration = 15f;
    [SerializeField]
    private float deceleration = 20f;
    [SerializeField]
    private Transform cameraTransform;

    

    [Header("NavMesh")]
    [SerializeField]
    private float sampleDistance = 0.3f;
    [SerializeField]
    private float maxHeightDifference = 0.3f;

    [Header("Edge Push")]
    [SerializeField]
    private float edgePushSpeed = 0.5f;
    [SerializeField]
    private float edgePushDuration = 0.15f;

    [SerializeField]
    private float edgeBounceThreshold = 2f;

    private Vector3 edgePushDirection;
    public float edgePushTimer { get; private set; }

    private Vector2 movementInput;
    public Vector3 currentVelocity;

    private PlayerCarryController controller;
    [SerializeField] float dropStopSpeed = 25f; 

    public Vector3 CurrentVelocity => currentVelocity;

    private void Start()
    {
        controller = GetComponent<PlayerCarryController>();

        bool found = NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas);

        if (found)
        {
            Debug.Log("NavMesh found at: " + hit.position);
            Debug.Log("Player position: " + transform.position);
            Debug.Log("Distance: " + Vector3.Distance(transform.position, hit.position));

            transform.position = hit.position;
        }
        else
        {
            Debug.LogError("NO NAVMESH FOUND NEAR PLAYER!");
        }
    }

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        ApplyMovement();
    }

    private void ApplyMovement()
    {
        if (cameraTransform == null)
            return;

        if (controller != null && controller.IsDropping)
        {
            edgePushTimer = 0;

            currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, Time.deltaTime * dropStopSpeed);

            if (currentVelocity.magnitude < 0.001f) currentVelocity = Vector3.zero;

            MoveOnNavMesh(currentVelocity, false);
            return;
        }


        //Handle edge push
        if (edgePushTimer > 0f)
        {
            edgePushTimer -= Time.deltaTime;

            //Vector3 pushVelocity = edgePushDirection * edgePushSpeed;

            //MoveOnNavMesh(pushVelocity, false);

            //return;

            movementInput = Vector3.zero;
        }

        //Get camera directions
        Vector3 cameraForward = cameraTransform.forward;
        Vector3 cameraRight = cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        //Calculate movement relative to camera
        Vector3 moveDirection = cameraForward * movementInput.y + cameraRight * movementInput.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        //Calculate target velocity
        Vector3 targetVelocity = moveDirection * movementSpeed;

        float currentAcceleration = movementInput.sqrMagnitude > 0.001f ? acceleration : deceleration;
        
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, currentAcceleration * Time.deltaTime);


        MoveOnNavMesh(currentVelocity, true);
    }

   
    private void MoveOnNavMesh(Vector3 velocity, bool allowEdgePush)
    {
        if (velocity.sqrMagnitude < 0.0001f)
            return;

        //Find current NavMesh position
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit currentHit, sampleDistance, NavMesh.AllAreas))
        {
            Debug.LogWarning("FAILED: Current position not on NavMesh");
            currentVelocity = Vector3.zero;
            return;
        }

        //Calculate desired movement
        Vector3 movement = velocity * Time.deltaTime;

        Vector3 targetPosition = currentHit.position + movement;

        //Check if movement crosses a NavMesh boundary
        bool isBlocked = NavMesh.Raycast(currentHit.position, targetPosition, out NavMeshHit rayHit, NavMesh.AllAreas);

        if (isBlocked)
        {
            EdgeBounce(velocity, rayHit.normal, allowEdgePush);
        }

       

        //var reflect = Vector3.Reflect(currentVelocity, rayHit.normal);

        //reflect.y = currentVelocity.y;

        //currentVelocity = reflect;



           
                
                
        
        
            
        

        //Find target position on NavMesh
        bool isValid = NavMesh.SamplePosition(targetPosition, out NavMeshHit targetHit, sampleDistance, NavMesh.AllAreas);

        if (!isValid)
        {
            Debug.LogWarning("FAILED: Target position not on NavMesh");
            currentVelocity = Vector3.zero;
            return;
        }

        //Prevent sudden vertical jumps
        float heightDifference = Mathf.Abs(targetHit.position.y - currentHit.position.y);

        if (heightDifference > maxHeightDifference)
        {
            currentVelocity = Vector3.zero;
            return;
        }

        //Move player onto NavMesh
        transform.position = targetHit.position;
    }


    private void EdgeBounce(Vector3 velocity, Vector3 normal, bool allowEdgePush)
    {
        if (!allowEdgePush)
        {


            //Stop push if it hits another boundary
            edgePushTimer = 0f;
            currentVelocity = Vector3.zero;
            return;
        }

        var bounceComposant = Vector3.Dot(velocity, normal);



        if (Mathf.Abs(bounceComposant) > edgeBounceThreshold)
        {
            ////Push backwards, opposite to movement
            //edgePushDirection = Vector3.Reflect(velocity.normalized, normal); ;
            //edgePushDirection.y = 0f;
            //edgePushDirection.Normalize();

            //edgePushTimer = edgePushDuration;
            velocity -= normal * bounceComposant * edgePushSpeed;

            edgePushTimer = edgePushDuration;
            
        }

        velocity -= normal * bounceComposant;


        currentVelocity = velocity;


    }

    public bool TryTeleportTo(Vector3 destination, Quaternion rotation, float searchRadius = 0.75f, float maxVerticalSnapDistance = 0.5f)
    {
        if (!isActiveAndEnabled) return false;

        if (!NavMesh.SamplePosition(destination, out NavMeshHit hit, Mathf.Max(0.01f, searchRadius), NavMesh.AllAreas) || Mathf.Abs(hit.position.y - destination.y) > Mathf.Max(0f, maxVerticalSnapDistance))
        {
            Debug.LogWarning("Teleport failed: put the arrival point near the destination NavMesh.", this);
            return false;
        }

        movementInput = Vector2.zero;
        currentVelocity = Vector3.zero;
        edgePushTimer = 0f;
        edgePushDirection = Vector3.zero;
        transform.SetPositionAndRotation(hit.position, rotation);
        return true;
    }

    public void Move(Vector2 movementVector)
    {
        movementInput = Vector2.ClampMagnitude(movementVector, 1f);
    }    
}
