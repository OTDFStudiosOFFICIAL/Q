using LogicGates;
using UnityEngine;

/* Uses De Morgan's Law. */

namespace LogicGates
{
    public class OR : MonoBehaviour
    {
        public static int Or(int a, int b)
        {
            return NAND.Nand(NOT.Not(a),NOT.Not(b));
        }
    }
}