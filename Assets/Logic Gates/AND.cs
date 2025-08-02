using UnityEngine;

namespace LogicGates
{
    public class AND : MonoBehaviour
    {
        public static int And(int a, int b)
        {
            /* This checks whether if A and B are the same value relating to each other.

            Truth table:

            | a - b | AND
            -------------
            | 0   0 FALSE
            | 0   1 FALSE
            | 1   0 FALSE
            | 1   1 TRUE*/
            if (a == 1 && b == 1)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}