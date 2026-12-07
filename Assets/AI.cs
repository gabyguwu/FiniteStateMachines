using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AI : MonoBehaviour
{
    NavMeshAgent agent;
    Animator anim;
    public Transform player;
    State currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (agent == null)
        {
            Debug.LogError($"{name}: Falta o componente NavMeshAgent no GameObject.", this);
        }

        if (anim == null)
        {
            Debug.LogError($"{name}: Falta o componente Animator no GameObject.", this);
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                Debug.LogWarning($"{name}: 'player' não foi atribuído no Inspector e nenhum objeto com a tag 'Player' foi encontrado.", this);
            }
        }

        currentState = new Idle(this.gameObject, agent, anim, player);
    }

    void Update()
    {
        if (currentState == null)
        {
            return;
        }

        State nextState = currentState.Process();
        if (nextState != null)
        {
            currentState = nextState;
        }
    }
}