using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Janken
{
    public class JankenTest : MonoBehaviour
    {
        private Janken _janken;

        // Start is called before the first frame update
        void Start()
        {
            _janken = new Janken();
            Janken();
        }

        private void Janken()
        {
            for (int i = 0; i < 3; ++i)
            {
                for(int j = 0; j < 3; ++j)
                {
                    var player = (ShotType)i;
                    var opponent = (ShotType)j;
                    var judge = _janken.Judgment(player, opponent);
                    Debug.Log($"{player} x {opponent} = {judge}");
                }
            }
        }
    }
}