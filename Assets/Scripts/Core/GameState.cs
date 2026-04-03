using System;

namespace DuesExMachina.Core
{
    [Serializable]
    public class GameState
    {
        public int Chapter = 1;
        public int Score;
        public bool IsGameOver;
        public bool IsVictory;

        public void Reset()
        {
            Chapter = 1;
            Score = 0;
            IsGameOver = false;
            IsVictory = false;
        }
    }
}
