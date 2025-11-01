namespace Tapsiriqq10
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
            car = new PictureBox();
            panelRoad = new Panel();
            line3 = new Panel();
            line2 = new Panel();
            line1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            btnLeft = new Button();
            btnRight = new Button();
            btnDown = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)car).BeginInit();
            panelRoad.SuspendLayout();
            SuspendLayout();
            // 
            // car
            // 
            car.Image = Properties.Resources.Screenshot_2025_11_01_184928;
            car.Location = new Point(225, 323);
            car.Name = "car";
            car.Size = new Size(159, 92);
            car.SizeMode = PictureBoxSizeMode.StretchImage;
            car.TabIndex = 0;
            car.TabStop = false;
            // 
            // panelRoad
            // 
            panelRoad.BackColor = SystemColors.ControlDarkDark;
            panelRoad.Controls.Add(line3);
            panelRoad.Controls.Add(line2);
            panelRoad.Controls.Add(line1);
            panelRoad.Controls.Add(car);
            panelRoad.Location = new Point(0, 0);
            panelRoad.Name = "panelRoad";
            panelRoad.Size = new Size(406, 456);
            panelRoad.TabIndex = 1;
            // 
            // line3
            // 
            line3.BackColor = SystemColors.ButtonFace;
            line3.Location = new Point(172, 313);
            line3.Name = "line3";
            line3.Size = new Size(35, 125);
            line3.TabIndex = 3;
            // 
            // line2
            // 
            line2.BackColor = SystemColors.ButtonFace;
            line2.Location = new Point(172, 156);
            line2.Name = "line2";
            line2.Size = new Size(35, 125);
            line2.TabIndex = 2;
            // 
            // line1
            // 
            line1.BackColor = SystemColors.ButtonFace;
            line1.Location = new Point(172, 0);
            line1.Name = "line1";
            line1.Size = new Size(35, 125);
            line1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.Location = new Point(573, 297);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 1;
            label1.Text = "Control";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.Location = new Point(462, 12);
            button1.Name = "button1";
            button1.Size = new Size(288, 110);
            button1.TabIndex = 2;
            button1.Text = "Break";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Green;
            button2.Location = new Point(462, 146);
            button2.Name = "button2";
            button2.Size = new Size(288, 110);
            button2.TabIndex = 3;
            button2.Text = "Gaz";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnLeft
            // 
            btnLeft.Location = new Point(462, 342);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(94, 29);
            btnLeft.TabIndex = 4;
            btnLeft.Text = "←";
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.Click += btnLeft_Click;
            // 
            // btnRight
            // 
            btnRight.Location = new Point(656, 342);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(94, 29);
            btnRight.TabIndex = 5;
            btnRight.Text = "→";
            btnRight.UseVisualStyleBackColor = true;
            btnRight.Click += btnRight_Click;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(560, 386);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(94, 29);
            btnDown.TabIndex = 6;
            btnDown.Text = "↓";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 50;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDown);
            Controls.Add(btnRight);
            Controls.Add(btnLeft);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(panelRoad);
            Name = "Form1";
            Text = "CarGame";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)car).EndInit();
            panelRoad.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox car;
        private Panel panelRoad;
        private Label label1;
        private Button button1;
        private Button button2;
        private Button btnLeft;
        private Button btnRight;
        private Button btnDown;
        private System.Windows.Forms.Timer timer1;
        private Panel line3;
        private Panel line2;
        private Panel line1;
    }
}
