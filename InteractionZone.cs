using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyNamespace
{
    public class InteractionZone : MonoBehaviour
    {
        public bool InteractionUI;
        // Start is called before the first frame update
        void Start()
        {
            InteractionUI = false;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Debug.Log("Collision");
                InteractionUI = true;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                InteractionUI = false;
            }
        }
    }
}

