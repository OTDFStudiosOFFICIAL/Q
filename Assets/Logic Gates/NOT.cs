using UnityEngine;

namespace LogicGates
{
    public class NOT : MonoBehaviour
    {
        /*
        ____________
        | a | NOT  |
        | 0 | TRUE |
        | 1 | FALSE|
        ------------

        */
        public static int Not(int a)
        {
            if (a == 0)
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