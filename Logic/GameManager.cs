using Minesweeper.Logic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Minesweeper {
    public class GameManager {



        public static  GameManager Instance = new GameManager();


        public frmMain window;


        public Block[,] Board;


        public static int BOARD_SIZE = 10;
        public static int NUMBER_OF_BOMBS = 40;

        public static int MINIMUM_BOMB_DISTANCE = 3;


        public int Flags = 0;


        private Block GetBlockFromLocation(int x, int y) {
            for (int i = 0; i < BOARD_SIZE; i++) {
                for (int j = 0; j < BOARD_SIZE; j++) {
                    if (i == x && j == y)
                        return Board[x, y];
                }
            }
            return null;
        }
        private void generateBomb(int minimumDistance = 4, int x=0, int y= 0) {
            int i = 0;
            int j = 0;
            Random random = new Random();
            do {
                i = random.Next(BOARD_SIZE);
                j = random.Next(BOARD_SIZE);


            } while (Math.Abs(i-x) == 1 || Math.Abs(j-y)==1 || Board[i,j].IsBomb || (x==i || y==j));

            Board[i,j].IsBomb = true;
            window.SetBlock_AsBomb(i, j, false);   
        }
        
        private void PlaceBombs(int n, int i = 0, int j = 0) {
            for (int t = 1; t <= n; t++) {
                generateBomb(MINIMUM_BOMB_DISTANCE, i, j);
            }
        }

        SoundManager soundManager;
        public void Setup(frmMain frm) {
            window = frm;

            InitalizeBoard();
            Flags = NUMBER_OF_BOMBS;
            window.SetRemainingFlagsAmount(Flags);


            soundManager = new SoundManager();
            window.OnBlockClick += Window_OnBlockClick;
            window.OnBlockFlag += Window_OnBlockFlag;
        }

        

        public void InitalizeBoard() {
            Board = new Block[BOARD_SIZE, BOARD_SIZE];

            for (int i = 0; i < BOARD_SIZE; i++) {
                for (int j = 0; j < BOARD_SIZE; j++) {
                    Board[i, j] = new Block();
                }
            }
        }

        public void GameOver() {
            soundManager.Play(SoundManager.enSoundEffects.Bomb);
            MessageBox.Show("Game over");
            Restart();
        }

        public void Restart() {
            for (int i = 0; i < BOARD_SIZE; i++) {
                for (int j = 0; j < BOARD_SIZE; j++) {
                    Board[i, j].FlagEnabled = false;
                    Board[i, j].IsBomb = false;
                    Board[i, j].IsVisited = false;
                    FirstClick = true;


                }
            }
            Flags = NUMBER_OF_BOMBS;
            window.SetRemainingFlagsAmount(Flags);
        }

        public void Explore(Block source) {
            if (source.GetValue() > 0) {
                source.IsVisited = true;
                return;

            }


            Queue<Block> queue = new Queue<Block>();

                

            queue.Enqueue(source);

            while (queue.Count > 0) {
                Block block = queue.Dequeue();
                block.IsVisited = true;


                Block[] adjacents = block.GetAdjacents();
                foreach (Block adjBlock in adjacents) {
                    
                    if (adjBlock != null) {
                        if (adjBlock.GetValue() > 0 && adjBlock.IsBomb == false && adjBlock.IsVisited == false) {
                            adjBlock.IsVisited = true;
                        }
                        else if (adjBlock.IsVisited == false && adjBlock.IsBomb == false) {
                            queue.Enqueue(adjBlock);
                        }
                    }
                    
                }


            }
        }


        bool FirstClick = true;
        private void Window_OnBlockClick(int i, int j) {
            if (FirstClick){
                PlaceBombs(NUMBER_OF_BOMBS, i,j);
                FirstClick = false;
            }


            Block block = GetBlockFromLocation(i, j);
            if (Board[i, j].IsBomb) {
                block.IsBomb = true;
                GameOver();
            }
            else {
                Explore(block);
            }

        }
        private void Window_OnBlockFlag(int i, int j) {

            Block block = GetBlockFromLocation(i, j);
            if (Flags > 0 || block.FlagEnabled) {
                block.FlagEnabled = !block.FlagEnabled;
                if (block.FlagEnabled) {
                    soundManager.Play(SoundManager.enSoundEffects.Flag);
                    Flags--;
                }
                else {
                    Flags++;
                }

                window.SetRemainingFlagsAmount(Flags);
            }



        }


        public static bool IsValidLocation(int i, int j) {
            return i >= 0 && j >= 0 && i < BOARD_SIZE && j < BOARD_SIZE;
        }
    }
}
