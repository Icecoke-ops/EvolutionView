namespace evolution
{
    partial class Evolution
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.Image = new System.Windows.Forms.PictureBox();
            this.runParm = new System.Windows.Forms.GroupBox();
            this.VariaType = new System.Windows.Forms.ComboBox();
            this.VariaRate = new System.Windows.Forms.NumericUpDown();
            this.killThreshold = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.runRate = new System.Windows.Forms.TrackBar();
            this.randomBlock = new System.Windows.Forms.Button();
            this.initEnv = new System.Windows.Forms.GroupBox();
            this.randomInit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.initB = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.initG = new System.Windows.Forms.NumericUpDown();
            this.label0 = new System.Windows.Forms.Label();
            this.initR = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Image)).BeginInit();
            this.runParm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.VariaRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.killThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.runRate)).BeginInit();
            this.initEnv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.initB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.initG)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.initR)).BeginInit();
            this.SuspendLayout();
            // 
            // Image
            // 
            this.Image.Location = new System.Drawing.Point(2, 2);
            this.Image.Name = "Image";
            this.Image.Size = new System.Drawing.Size(725, 725);
            this.Image.TabIndex = 0;
            this.Image.TabStop = false;
            // 
            // runParm
            // 
            this.runParm.Controls.Add(this.VariaType);
            this.runParm.Controls.Add(this.VariaRate);
            this.runParm.Controls.Add(this.killThreshold);
            this.runParm.Controls.Add(this.label6);
            this.runParm.Controls.Add(this.label5);
            this.runParm.Controls.Add(this.label4);
            this.runParm.Controls.Add(this.label3);
            this.runParm.Controls.Add(this.runRate);
            this.runParm.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.runParm.Location = new System.Drawing.Point(733, 123);
            this.runParm.Name = "runParm";
            this.runParm.Size = new System.Drawing.Size(305, 190);
            this.runParm.TabIndex = 3;
            this.runParm.TabStop = false;
            this.runParm.Text = "运行参数";
            // 
            // VariaType
            // 
            this.VariaType.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.VariaType.FormattingEnabled = true;
            this.VariaType.Items.AddRange(new object[] {
            "随机数值",
            "正态随机"});
            this.VariaType.Location = new System.Drawing.Point(82, 156);
            this.VariaType.Name = "VariaType";
            this.VariaType.Size = new System.Drawing.Size(127, 22);
            this.VariaType.TabIndex = 8;
            this.VariaType.Text = "正态随机";
            // 
            // VariaRate
            // 
            this.VariaRate.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.VariaRate.Location = new System.Drawing.Point(82, 114);
            this.VariaRate.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.VariaRate.Name = "VariaRate";
            this.VariaRate.Size = new System.Drawing.Size(127, 23);
            this.VariaRate.TabIndex = 7;
            this.VariaRate.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // killThreshold
            // 
            this.killThreshold.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.killThreshold.Location = new System.Drawing.Point(82, 73);
            this.killThreshold.Maximum = new decimal(new int[] {
            765,
            0,
            0,
            0});
            this.killThreshold.Name = "killThreshold";
            this.killThreshold.Size = new System.Drawing.Size(127, 23);
            this.killThreshold.TabIndex = 6;
            this.killThreshold.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(6, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "变异方式";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(6, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 16);
            this.label5.TabIndex = 3;
            this.label5.Text = "变异概率";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(5, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "死亡阈值";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(5, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "运行速度";
            // 
            // runRate
            // 
            this.runRate.Location = new System.Drawing.Point(71, 29);
            this.runRate.Minimum = 1;
            this.runRate.Name = "runRate";
            this.runRate.Size = new System.Drawing.Size(226, 45);
            this.runRate.TabIndex = 0;
            this.runRate.Value = 1;
            // 
            // randomBlock
            // 
            this.randomBlock.Location = new System.Drawing.Point(733, 319);
            this.randomBlock.Name = "randomBlock";
            this.randomBlock.Size = new System.Drawing.Size(305, 35);
            this.randomBlock.TabIndex = 4;
            this.randomBlock.Text = "随机对象";
            this.randomBlock.UseVisualStyleBackColor = true;
            this.randomBlock.Click += new System.EventHandler(this.randomBlock_Click);
            // 
            // initEnv
            // 
            this.initEnv.Controls.Add(this.randomInit);
            this.initEnv.Controls.Add(this.label2);
            this.initEnv.Controls.Add(this.initB);
            this.initEnv.Controls.Add(this.label1);
            this.initEnv.Controls.Add(this.initG);
            this.initEnv.Controls.Add(this.label0);
            this.initEnv.Controls.Add(this.initR);
            this.initEnv.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.initEnv.Location = new System.Drawing.Point(733, 12);
            this.initEnv.Name = "initEnv";
            this.initEnv.Size = new System.Drawing.Size(305, 102);
            this.initEnv.TabIndex = 0;
            this.initEnv.TabStop = false;
            this.initEnv.Text = "初始环境色";
            // 
            // randomInit
            // 
            this.randomInit.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.randomInit.Location = new System.Drawing.Point(11, 62);
            this.randomInit.Name = "randomInit";
            this.randomInit.Size = new System.Drawing.Size(288, 32);
            this.randomInit.TabIndex = 6;
            this.randomInit.Text = "随机初始化";
            this.randomInit.UseVisualStyleBackColor = true;
            this.randomInit.Click += new System.EventHandler(this.randomInit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(219, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "B";
            // 
            // initB
            // 
            this.initB.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.initB.Location = new System.Drawing.Point(237, 28);
            this.initB.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.initB.Name = "initB";
            this.initB.Size = new System.Drawing.Size(60, 26);
            this.initB.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(115, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(15, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "G";
            // 
            // initG
            // 
            this.initG.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.initG.Location = new System.Drawing.Point(133, 26);
            this.initG.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.initG.Name = "initG";
            this.initG.Size = new System.Drawing.Size(60, 26);
            this.initG.TabIndex = 2;
            // 
            // label0
            // 
            this.label0.AutoSize = true;
            this.label0.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label0.Location = new System.Drawing.Point(8, 29);
            this.label0.Name = "label0";
            this.label0.Size = new System.Drawing.Size(15, 16);
            this.label0.TabIndex = 1;
            this.label0.Text = "R";
            // 
            // initR
            // 
            this.initR.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.initR.Location = new System.Drawing.Point(26, 24);
            this.initR.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.initR.Name = "initR";
            this.initR.Size = new System.Drawing.Size(60, 26);
            this.initR.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(733, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(145, 35);
            this.button1.TabIndex = 5;
            this.button1.Text = "收割";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(893, 360);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(145, 35);
            this.button2.TabIndex = 6;
            this.button2.Text = "繁殖";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(733, 401);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(145, 35);
            this.button3.TabIndex = 7;
            this.button3.Text = "自动";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Enabled = false;
            this.button4.Location = new System.Drawing.Point(893, 401);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(145, 35);
            this.button4.TabIndex = 8;
            this.button4.Text = "暂停";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // Evolution
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1046, 731);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.initEnv);
            this.Controls.Add(this.randomBlock);
            this.Controls.Add(this.runParm);
            this.Controls.Add(this.Image);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Evolution";
            this.Text = "Evolution";
            ((System.ComponentModel.ISupportInitialize)(this.Image)).EndInit();
            this.runParm.ResumeLayout(false);
            this.runParm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.VariaRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.killThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.runRate)).EndInit();
            this.initEnv.ResumeLayout(false);
            this.initEnv.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.initB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.initG)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.initR)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox Image;
        private System.Windows.Forms.GroupBox runParm;
        private System.Windows.Forms.Button randomBlock;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar runRate;
        private System.Windows.Forms.GroupBox initEnv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown initB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown initG;
        private System.Windows.Forms.Label label0;
        private System.Windows.Forms.NumericUpDown initR;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button randomInit;
        private System.Windows.Forms.ComboBox VariaType;
        private System.Windows.Forms.NumericUpDown VariaRate;
        private System.Windows.Forms.NumericUpDown killThreshold;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}

