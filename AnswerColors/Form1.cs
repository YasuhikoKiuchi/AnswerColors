namespace AnswerColors
{
    public partial class Form1 : Form
    {
        private Color[] colors = { Color.Blue, Color.Red, Color.Lime, Color.Yellow }; // 色

        private List<PictureBox[]> pictureBoxes = new(); // 問題表示用および回答表示用のピクチャーボックス。1要素で1列分


        public Form1()
        {
            InitializeComponent();

            Init();

            GiveQuestion(); // 追加
        }

        private void Init()
        {
            for (int i = 0; i < 4; i++) // 列の繰り返し
            {
                Put(i);
            }

            // --- 追加ここから ---
            Button btnAnswer = new Button();
            btnAnswer.SetBounds(64, 380, 180, 24);
            btnAnswer.Text = "回答する";
            btnAnswer.Click += btnAnswer_click;
            Controls.Add(btnAnswer);
            // --- 追加ここまで ---
        }

        private void Put(int i) // 1列分のコントロールを配置する
        {
            int x = i * 180 + 64; // 列の左上のX座標
            int y = 50; // 列の左上のY座標

            // 色表示用ピクチャーボックスを配置
            PictureBox[] pp = new PictureBox[2];
            for (int j = 0; j < 2; j++) // 段の繰り返し
            {
                PictureBox p = new PictureBox();
                p.SetBounds(x, y + j * 160, 128, 128);
                p.BackColor = Color.Black;
                this.Controls.Add(p);
                pp[j] = p;
            }
            pictureBoxes.Add(pp); // ピクチャーボックスを保持

            // 色選択ボタンを配置
            for (int j = 0; j < 4; j++)
            {
                Button b = new Button();
                b.SetBounds(x + j * 32, y + 288, 32, 32);
                b.BackColor = colors[j];
                b.Click += button_click;
                b.Tag = new int[] { i, j };
                this.Controls.Add(b);
            }
        }

        private void button_click(object? sender, EventArgs e)
        {
            Button? b = sender as Button;
            int[]? ij = b?.Tag as int[];
            if (b == null || ij == null) return;

            pictureBoxes[ij[0]][1].BackColor = colors[ij[1]];
        }

        private Random random = new Random(); // 乱数発生用

        private Color[] answer = new Color[4]; // 答え格納用


        private void GiveQuestion() // 問題を作る
        {
            for (int i = 0; i < 4; i++)
            {
                answer[i] = colors[random.Next(0, 4)]; // 答えを決める
                pictureBoxes[i][0].BackColor = answer[i]; // 上の段に答えを表示
                pictureBoxes[i][1].BackColor = Color.Black; // 下の段は黒にしておく
            }

            SetTimer(); // (後編追加)タイマー開始
        }

        private void btnAnswer_click(object? sender, EventArgs e)
        {
            if (Check())
            {
                for (int i = 0; i < 4; i++)
                {
                    pictureBoxes[i][0].BackColor = answer[i];
                }
                MessageBox.Show(this, "正解!");
                wait -= 500;                // (後編追加)待ち時間を500ミリ秒減らす
                if (wait < 500) wait = 500; // (後編追加)待ち時間が500を下回ったら、500にセットしなおす(0とかマイナスになってしまわないように)
                GiveQuestion();
            }
            else
            {
                MessageBox.Show(this, "不正解!");
            }
        }

        private bool Check()
        {
            int ct = 0;

            for (int i = 0; i < 4; i++)
            {
                if (answer[i] == pictureBoxes[i][1].BackColor)
                {
                    ct++;
                }
            }

            return ct == 4;
        }

        // ============================================================ 後編追加部分

        private System.Windows.Forms.Timer timer = new(); // 出題タイマー

        private int wait = 3000; // 解答表示時間

        private void SetTimer() // タイマーを設定し、開始させる
        {
            EnableButtons(false); // (追加)ボタンを非活性にする

            timer.Tick += TurnOver; // TICKイベントメソッド設定
            timer.Interval = wait; // インターバル設定
            timer.Start(); // タイマー開始
        }

        private void TurnOver(object? sender, EventArgs e) // ひっくり返す
        {
            timer.Stop(); // タイマー停止

            for (int i = 0; i < 4; i++) // 各列について処理
            {
                pictureBoxes[i][0].BackColor = Color.Black; // 上段のピクチャボックスの背景色を黒にする
            }

            EnableButtons(true); // (追加)ボタンを活性にする
        }

        private void EnableButtons(bool sw) // ボタンの活性・非活性を制御する
        {
            foreach (var b in Controls) // フォームに存在するコントロール1つ1つについて処理する
            {
                if (b != null && b is Button) // コントロールがNULLでなく、ボタンだったら
                {
                    (b as Button).Enabled = sw; // 活性・非活性を設定する
                }
            }
        }

        private void Form1_DoubleClick(object sender, EventArgs e)
        {
            GiveQuestion();
        }
    }
}
