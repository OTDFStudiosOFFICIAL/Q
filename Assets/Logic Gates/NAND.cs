using LogicGates;
using UnityEngine;

namespace LogicGates
{
    public class NAND : MonoBehaviour
    {
        public static int Nand(int a, int b)
        {
            return NOT.Not(AND.And(a,b));
        }
    }
}