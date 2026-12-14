using UnityEngine;



public class CameraWallCollision : MonoBehaviour

{

    public Transform player;

    public float minDistanceFromWall = 15f;

    public float minDistanceFromPlayer = 45f; // Never zooms inside your character!



    private void LateUpdate()

    {

        if (player == null) return;



        Vector3 headPos = player.position + Vector3.up * 30f;

        Vector3 dir = transform.position - headPos;

        float dist = dir.magnitude;



        if (dist < 1f) return;



        RaycastHit[] hits = Physics.RaycastAll(headPos, dir.normalized, dist, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        float closestWallDist = dist;



        foreach (RaycastHit hit in hits)

        {

            if (hit.transform.root == player.root) continue; // Ignore player & sword completely!

            if (hit.distance < closestWallDist)

                closestWallDist = hit.distance;

        }



        if (closestWallDist < dist)

        {

            float safeDist = Mathf.Max(minDistanceFromPlayer, closestWallDist - minDistanceFromWall);

            transform.position = headPos + dir.normalized * safeDist;

        }

    }

}