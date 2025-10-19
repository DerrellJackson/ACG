using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WateringCanEffects : MonoBehaviour
{
    [SerializeField] ParticleSystem particle;
    bool wasTipped = false;

    void Update()
    {
        bool isTipped = Vector3.Dot(transform.forward, Vector3.down) > 0;

        if (isTipped && !wasTipped)
        {
            particle.Play();
        }
        else if (wasTipped && !isTipped)
        {
            particle.Stop();
        }

        wasTipped = isTipped;
    }
}
