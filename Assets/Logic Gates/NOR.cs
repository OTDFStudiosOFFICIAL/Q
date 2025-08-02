using LogicGates;
using UnityEngine;

namespace LogicGates
{
    public class NOR : MonoBehaviour
    {
        public static int Nor(int a, int b)
        {
            return NOT.Not(OR.Or(a,b));
        }
    }
}