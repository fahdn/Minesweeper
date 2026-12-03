using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Minesweeper.Logic {
    
    public class Block {


        private bool visited { get; set; } = false;
        private bool bomb { get; set; } = false;
        private bool flag { get; set; } = false;
        public Point GetLocation() {
            for (int i = 0; i < GameManager.BOARD_SIZE; i++) {
                for (int j = 0; j < GameManager.BOARD_SIZE; j++) {
                    if (GameManager.Instance.Board[i,j] == this)
                         return new Point(i, j);
                }
            }

            return new Point(-1, -1);
        }

        public bool IsBomb { 
            get
            {
                return bomb;
            }
            set
            {
                Point location = GetLocation();
                bomb = value;
                GameManager.Instance.window.SetBlock_AsBomb(location.X, location.Y, bomb);

            }
        }
        public bool FlagEnabled { 
            get
            {
                return flag;
            }
            set
            {
                Point location = GetLocation();

                flag = value;
                GameManager.Instance.window.SetBlock_AsFlag(location.X, location.Y, flag);

            }
        }

        public bool IsVisited { 
            get
            {
                return visited;
            }
            set 
            {
                Point location = this.GetLocation();

                visited = value;
                GameManager.Instance.window.SetBlock_AsVisited(location.X, location.Y, visited);
                if (this.GetValue() > 0)
                    GameManager.Instance.window.SetBlock_Text(location.X, location.Y, this.GetValue().ToString());

                if (visited == false)
                    GameManager.Instance.window.SetBlock_Text(location.X, location.Y, "");
            }
        }


        public Block[] GetAdjacents() {
            Point p = GetLocation();
            int i = p.X;
            int j = p.Y;



            Block[] adjacents = new Block[9];
            // Top-left
            if (GameManager.IsValidLocation(i - 1, j - 1) && GameManager.Instance.Board[i - 1, j - 1] != null) {
                adjacents[0] = GameManager.Instance.Board[i - 1, j - 1];
            }
            // Top
            if (GameManager.IsValidLocation(i - 1, j) && GameManager.Instance.Board[i - 1, j] != null) {
                adjacents[1] = GameManager.Instance.Board[i - 1, j];
            }
            // Top-right
            if (GameManager.IsValidLocation(i - 1, j + 1) && GameManager.Instance.Board[i - 1, j + 1] != null) {
                adjacents[2] = GameManager.Instance.Board[i - 1, j + 1];
            }
            // Left
            if (GameManager.IsValidLocation(i, j - 1) && GameManager.Instance.Board[i, j - 1] != null) {
                adjacents[3] = GameManager.Instance.Board[i, j - 1];
            }
            // Center (itself)
            //if (GameManager.IsValidLocation(i, j) && GameManager.Instance.Board[i, j] != null) {
            //    adjacents[4] = GameManager.Instance.Board[i, j];
            //}
            // Right
            if (GameManager.IsValidLocation(i, j + 1) && GameManager.Instance.Board[i, j + 1] != null) {
                adjacents[5] = GameManager.Instance.Board[i, j + 1];
            }
            // Bottom-left
            if (GameManager.IsValidLocation(i + 1, j - 1) && GameManager.Instance.Board[i + 1, j - 1] != null) {
                adjacents[6] = GameManager.Instance.Board[i + 1, j - 1];
            }
            // Bottom
            if (GameManager.IsValidLocation(i + 1, j) && GameManager.Instance.Board[i + 1, j] != null) {
                adjacents[7] = GameManager.Instance.Board[i + 1, j];
            }
            // Bottom-right
            if (GameManager.IsValidLocation(i + 1, j + 1) && GameManager.Instance.Board[i + 1, j + 1] != null) {
                adjacents[8] = GameManager.Instance.Board[i + 1, j + 1];
            }

            return adjacents;
        }

        public int GetValue() {
            
            Block[] adjacents = GetAdjacents();

            int value = 0;
            foreach (Block block in adjacents) {
                if (block != null && block.IsBomb) {
                    value++;
                }
            }



            return value;
        }


        
        




    }
}
