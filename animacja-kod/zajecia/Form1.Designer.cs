namespace zajecia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            button_stop = new Button();
            button_start = new Button();
            button_save = new Button();
            button_load = new Button();
            Mode = new GroupBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            radioButton1_Bounce = new RadioButton();
            radioButton2_Crash = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            Mode.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(594, 444);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.SizeChanged += pictureBox1_SizeChanged;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(button_stop, 0, 0);
            tableLayoutPanel2.Controls.Add(button_start, 0, 1);
            tableLayoutPanel2.Controls.Add(button_save, 0, 2);
            tableLayoutPanel2.Controls.Add(button_load, 0, 3);
            tableLayoutPanel2.Controls.Add(Mode, 0, 4);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(603, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 5;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Size = new Size(194, 444);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // button_stop
            // 
            button_stop.Dock = DockStyle.Fill;
            button_stop.Location = new Point(3, 3);
            button_stop.Name = "button_stop";
            button_stop.Size = new Size(188, 82);
            button_stop.TabIndex = 0;
            button_stop.Text = "Stop";
            button_stop.UseVisualStyleBackColor = true;
            button_stop.Click += button_stop_Click;
            // 
            // button_start
            // 
            button_start.Dock = DockStyle.Fill;
            button_start.Location = new Point(3, 91);
            button_start.Name = "button_start";
            button_start.Size = new Size(188, 82);
            button_start.TabIndex = 1;
            button_start.Text = "Start";
            button_start.UseVisualStyleBackColor = true;
            button_start.Click += button_start_Click;
            // 
            // button_save
            // 
            button_save.Dock = DockStyle.Fill;
            button_save.Location = new Point(3, 179);
            button_save.Name = "button_save";
            button_save.Size = new Size(188, 82);
            button_save.TabIndex = 2;
            button_save.Text = "Save";
            button_save.UseVisualStyleBackColor = true;
            button_save.Click += button_save_Click;
            // 
            // button_load
            // 
            button_load.Dock = DockStyle.Fill;
            button_load.Location = new Point(3, 267);
            button_load.Name = "button_load";
            button_load.Size = new Size(188, 82);
            button_load.TabIndex = 3;
            button_load.Text = "Load";
            button_load.UseVisualStyleBackColor = true;
            button_load.Click += button_load_Click;
            // 
            // Mode
            // 
            Mode.Controls.Add(tableLayoutPanel3);
            Mode.Dock = DockStyle.Fill;
            Mode.Location = new Point(3, 355);
            Mode.Name = "Mode";
            Mode.Size = new Size(188, 86);
            Mode.TabIndex = 4;
            Mode.TabStop = false;
            Mode.Text = "Mode";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.Controls.Add(radioButton1_Bounce, 1, 0);
            tableLayoutPanel3.Controls.Add(radioButton2_Crash, 1, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 23);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(182, 60);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // radioButton1_Bounce
            // 
            radioButton1_Bounce.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            radioButton1_Bounce.AutoSize = true;
            radioButton1_Bounce.Location = new Point(33, 3);
            radioButton1_Bounce.Name = "radioButton1_Bounce";
            radioButton1_Bounce.Size = new Size(115, 24);
            radioButton1_Bounce.TabIndex = 0;
            radioButton1_Bounce.TabStop = true;
            radioButton1_Bounce.Text = "Bounce";
            radioButton1_Bounce.UseVisualStyleBackColor = true;
            radioButton1_Bounce.CheckedChanged += radioButton1_Bounce_CheckedChanged;
            // 
            // radioButton2_Crash
            // 
            radioButton2_Crash.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            radioButton2_Crash.AutoSize = true;
            radioButton2_Crash.Location = new Point(33, 33);
            radioButton2_Crash.Name = "radioButton2_Crash";
            radioButton2_Crash.Size = new Size(115, 24);
            radioButton2_Crash.TabIndex = 1;
            radioButton2_Crash.TabStop = true;
            radioButton2_Crash.Text = "Crash";
            radioButton2_Crash.UseVisualStyleBackColor = true;
            radioButton2_Crash.CheckedChanged += radioButton2_Crash_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Animation";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            Mode.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Button button_stop;
        private Button button_start;
        private Button button_save;
        private Button button_load;
        private GroupBox Mode;
        private RadioButton radioButton2_Crash;
        private RadioButton radioButton1_Bounce;
        private TableLayoutPanel tableLayoutPanel3;
    }
}
