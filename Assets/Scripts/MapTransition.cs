using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapTransition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D mapBoundry;
    CinemachineConfiner confiner;
    [SerializeField] Direction direction;
    [SerializeField] Transform teleportTargetPosition;
    [SerializeField] float additivepos = 2f;

    enum Direction {Up, Down, Left, Right, Teleport}

    private void Awake()
    {
        confiner = FindAnyObjectByType<CinemachineConfiner>();
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            confiner.m_BoundingShape2D = mapBoundry;
            UpdatePlayerPosition(collision.gameObject);
        }
    }

    private void UpdatePlayerPosition(GameObject Player)
    {
        if (direction == Direction.Teleport)
        {
            Player.transform.position = teleportTargetPosition.position;

            return;
        }
        Vector3 newPos = Player.transform.position;

        switch (direction)
        {
            case Direction.Up:
                newPos.y += additivepos;
                break;

            case Direction.Down:
                newPos.y -= additivepos;
                break;

            case Direction.Left:
                newPos.x += additivepos;
                break;

            case Direction.Right:
                newPos.x -= additivepos;
                break;
        }

        Player.transform.position = newPos;
    }
}
