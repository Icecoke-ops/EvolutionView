using OpenCvSharp;
using OpenCvSharp.Extensions;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evolution
{
    public partial class Evolution : Form
    {
        private static int ImageSize = 725;
        private static int Number = 30;
        private static int MarginSize = 3;
        private static int BoxSize = (ImageSize - MarginSize * (Number + 1)) / Number;

        private Mat frame = Utils.CreateBlackImage(ImageSize, ImageSize);
        private Gene?[,] gene = new Gene?[Number, Number];

        private bool paly = false;
        public Evolution()
        {
            InitializeComponent();
            this.ShowPic();
        }

        private void ShowPic()
        {
            Utils.DrawRectangle(this.frame, 0, 0, ImageSize, ImageSize, (int)this.initR.Value, (int)this.initG.Value, (int)this.initB.Value);
            for (int i = 0; i < Number; i++)
            {
                for (int j = 0; j < Number; j++)
                {
                    if (this.gene[i, j] is null) continue;

                    var currentGene = this.gene[i, j].Value;
                    int x = (MarginSize + BoxSize) * i + MarginSize;
                    int y = (MarginSize + BoxSize) * j + MarginSize;
                    Utils.DrawRectangle(this.frame, x, y, BoxSize, BoxSize, currentGene.R, currentGene.G, currentGene.B);
                }
            }
            this.Image.Image = frame.ToBitmap();
        }


        private void Kill()
        {
            Gene bg = new Gene((int)this.initR.Value, (int)this.initG.Value, (int)this.initB.Value);
            for (int i = 0; i < Number; i++)
            {
                for (int j = 0; j < Number; j++)
                {
                    if (this.gene[i, j] is null) continue;

                    var currentGene = this.gene[i, j].Value;
                    if (bg - currentGene > this.killThreshold.Value) this.gene[i, j] = null;
                }
            }
            this.ShowPic();
        }

        private void Sire()
        {
            Gene bg = new Gene((int)this.initR.Value, (int)this.initG.Value, (int)this.initB.Value);
            for (int i = 0; i < Number; i++)
            {
                for (int j = 0; j < Number; j++)
                {
                    if (this.gene[i, j] is null) continue;
                    var currentGene = this.gene[i, j].Value;

                    int x = i + Utils.RandomInt(-1, 1);
                    int y = j + Utils.RandomInt(-1, 1);
                    if (x < 0 || y < 0 || x >= Number || y >= Number) continue;

                    if (this.gene[x, y] is null)
                    {
                        this.gene[x, y] = new Gene(currentGene.R, currentGene.G, currentGene.B);
                    }
                    else
                    {
                        var tarGene = this.gene[x, y].Value;
                        int type = this.VariaType.Text == "正态随机" ? 1 : 0;
                        this.gene[x, y] = Utils.CrossOver(bg, currentGene, tarGene, type, (int)this.VariaRate.Value);
                    }
                }
            }
            this.ShowPic();
        }

        private void randomInit_Click(object sender, EventArgs e)
        {
            this.initR.Value = Utils.RandomInt(0, 255);
            this.initG.Value = Utils.RandomInt(0, 255);
            this.initB.Value = Utils.RandomInt(0, 255);
            this.ShowPic();
        }

        private void randomBlock_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < Number; i++)
            {
                for (int j = 0; j < Number; j++)
                {
                    this.gene[i, j] = new Gene(Utils.RandomInt(0, 255), Utils.RandomInt(0, 255), Utils.RandomInt(0, 255));
                }
            }
            this.ShowPic();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Kill();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Sire();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            button3.Enabled = false;
            button4.Enabled = true;
            this.paly = true;

            while (this.paly)
            {
                int DelayTime = 500 / this.runRate.Value;

                this.Kill();
                await Task.Delay(DelayTime);
                this.Sire();
                await Task.Delay(DelayTime);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button3.Enabled = true;
            button4.Enabled = false;
            this.paly = false;
        }
    }
}
