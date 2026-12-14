using UnityEngine;



public class RainFollow : MonoBehaviour

{

    public float heightAbovePlayer = 25f;

    private Transform player;



    void Start()

    {

        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null) player = p.transform;

    }



    void LateUpdate()

    {

        if (player == null) return;

        transform.position = new Vector3(player.position.x, player.position.y + heightAbovePlayer, player.position.z);

    }

}