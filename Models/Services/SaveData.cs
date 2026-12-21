using System;
using System.Collections.Generic;
using System.Text;

namespace BreakoutGame.Models
{
    public class SaveData
    {
        public int hiScore { get; set; }
        public int difficulty { get; set; } = 1; //0 is easy, 1 is medium and 2 is hard
        public string ballColor { get; set; } = "HotPink";
        public int paddleSize { get; set; } = 1;
        public string paddleImagePath { get; set; } = "";
        public int[] levelBest { get; set; } = new int[3];
        public int levelsUnlocked { get; set; } = 1;
    }
}
