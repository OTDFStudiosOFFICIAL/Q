using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace LogicGates
{
    public class ExNOR : MonoBehaviour
    {
        public static int Exnor(int a,int b)
        {
            return NOT.Not(ExOR.Exor(a,b));
        }
    }
}