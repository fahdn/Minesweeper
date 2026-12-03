using Minesweeper.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Minesweeper {
    public partial class frmMain : Form {

        public static Color VISITED_COLOR = Color.Green;
        public static Color UNVISITED_COLOR = Color.DimGray;


        public event Action<int, int> OnBlockClick;
        public event Action<int, int> OnBlockFlag;
        protected void RaiseOnBlockClickEvent(int i, int j) {
            OnBlockClick?.Invoke(i, j);
        }
        protected void RaiseOnBlockFlagEvent(int i, int j) {
            OnBlockFlag?.Invoke(i, j);

        }

        Button[,] btnBlocks;
        public frmMain() {
            btnBlocks = new Button[GameManager.BOARD_SIZE, GameManager.BOARD_SIZE];
            InitializeComponent();




        }
        private void frmMain_Load(object sender, EventArgs e) {
            Initalize_ButtonBlocks();


            //SetBlock_AsBomb(0, 0);
            //SetBlock_AsFlag(0, 1);

            //SetBlock_Text(0, 3, "4");

            //SetBlock_AsVisited(0, 4);
        }


        private void Initalize_ButtonBlocks() {
            this.tableLayoutPanel1.ColumnCount = GameManager.BOARD_SIZE;
            this.tableLayoutPanel1.RowCount = GameManager.BOARD_SIZE;



            for (int i = 0; i < GameManager.BOARD_SIZE; i++) {
                this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, (float)100/GameManager.BOARD_SIZE));
                this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, (float)100 / GameManager.BOARD_SIZE));
                for (int j = 0; j < GameManager.BOARD_SIZE; j++) {
                    Button btn = new Button();
                    btn.AutoSize = true;
                    btn.BackColor = UNVISITED_COLOR;
                    btn.BackgroundImageLayout = ImageLayout.None;
                    btn.Dock = DockStyle.Fill;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseDownBackColor = Color.PowderBlue;
                    btn.FlatAppearance.MouseOverBackColor = Color.Orange;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Font = new Font("Century Schoolbook", 14F);
                    btn.ForeColor = Color.White;
                    btn.Location = new Point(5, 5);
                    btn.Name = string.Format("button {0},{1}", i, j);
                    btn.Size = new Size(72, 53);
                    btn.TabIndex = 0;
                    btn.UseVisualStyleBackColor = false;
                    btn.Tag = string.Format("{0},{1}", i, j);
                    btn.BackgroundImageLayout = ImageLayout.Zoom;


                    btn.Click += Handle_BlockClick;
                    btn.MouseDown += Handle_BlockFlag;


                    this.tableLayoutPanel1.Controls.Add(btn);

                    btnBlocks[i, j] = btn;

                }
            }
        }

        private void Handle_BlockFlag(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Right) {
                Button btn = sender as Button;

                string tagString = btn.Tag as string;
                string[] words = tagString.Split(',');
                int i = Convert.ToInt32(words[0]);
                int j = Convert.ToInt32(words[1]);


                RaiseOnBlockFlagEvent(i, j);

            }
        }



        private void Handle_BlockClick(object sender, EventArgs e) {
            Button btn = sender as Button;

            string tagString = btn.Tag as string;
            string[] words = tagString.Split(',');
            int i = Convert.ToInt32(words[0]);
            int j = Convert.ToInt32(words[1]);


            RaiseOnBlockClickEvent(i, j);
        }

        public void SetBlock_AsBomb(int i, int j, bool state = true) {

            if (state)
                btnBlocks[i, j].BackgroundImage = Resources.Bomb;
            else
                btnBlocks[i, j].BackgroundImage = null;
        }
        public void SetBlock_AsVisited(int i, int j, bool state = true) {

            if (state)
                btnBlocks[i, j].BackColor = VISITED_COLOR;
            else
                btnBlocks[i, j].BackColor = UNVISITED_COLOR;
        }

        public void SetBlock_AsFlag(int i, int j, bool state = true) {
            if (state)
                btnBlocks[i, j].BackgroundImage = Resources.Flag;
            else
                btnBlocks[i, j].BackgroundImage = null;
        }

        public void SetBlock_Text(int i, int j, string text) {
            btnBlocks[i, j].Text = text;
        }
        
        public void SetRemainingFlagsAmount(int remainingFlags) {
            lblFlags.Text = remainingFlags.ToString();
        }




        public void Add(Button btn, int i, int j) {
            this.tableLayoutPanel1.Controls.Add(btn, i, j);
        }

        private void btRestart_Click(object sender, EventArgs e) {
            GameManager.Instance.Restart();
        }
    }
}
