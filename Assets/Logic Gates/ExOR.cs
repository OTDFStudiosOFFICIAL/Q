using LogicGates;
using UnityEngine;

namespace LogicGates
{
    public class ExOR : MonoBehaviour
    {
        public static int Exor(int a, int b)
        {
            return AND.And(OR.Or(a,b),NAND.Nand(a,b));
        }
    }
}