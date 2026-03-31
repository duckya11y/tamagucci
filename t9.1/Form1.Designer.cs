namespace t9._1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.HealthProgress = new System.Windows.Forms.ProgressBar();
            this.Snorlex = new System.Windows.Forms.PictureBox();
            this.DrinkProgress = new System.Windows.Forms.ProgressBar();
            this.EetProgress = new System.Windows.Forms.ProgressBar();
            this.DrinkButton = new System.Windows.Forms.Button();
            this.EetButton = new System.Windows.Forms.Button();
            this.HealthLabel = new System.Windows.Forms.Label();
            this.DrinkLabel = new System.Windows.Forms.Label();
            this.ScoreLabel = new System.Windows.Forms.Label();
            this.EetLabel = new System.Windows.Forms.Label();
            this.HealthTimer = new System.Windows.Forms.Timer(this.components);
            this.DrinkTimer = new System.Windows.Forms.Timer(this.components);
            this.EetTimer = new System.Windows.Forms.Timer(this.components);
            this.ScoreTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.Snorlex)).BeginInit();
            this.SuspendLayout();
            // 
            // HealthProgress
            // 
            this.HealthProgress.Location = new System.Drawing.Point(121, 684);
            this.HealthProgress.Name = "HealthProgress";
            this.HealthProgress.Size = new System.Drawing.Size(1331, 121);
            this.HealthProgress.TabIndex = 0;
            this.HealthProgress.Value = 100;
            // 
            // Snorlex
            // 
            this.Snorlex.Image = global::t9._1.Properties.Resources.snorlax_full;
            this.Snorlex.Location = new System.Drawing.Point(581, 211);
            this.Snorlex.Name = "Snorlex";
            this.Snorlex.Size = new System.Drawing.Size(408, 450);
            this.Snorlex.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Snorlex.TabIndex = 1;
            this.Snorlex.TabStop = false;
            // 
            // DrinkProgress
            // 
            this.DrinkProgress.Location = new System.Drawing.Point(961, 27);
            this.DrinkProgress.Name = "DrinkProgress";
            this.DrinkProgress.Size = new System.Drawing.Size(597, 76);
            this.DrinkProgress.TabIndex = 2;
            this.DrinkProgress.Value = 100;
            // 
            // EetProgress
            // 
            this.EetProgress.Location = new System.Drawing.Point(12, 27);
            this.EetProgress.Name = "EetProgress";
            this.EetProgress.Size = new System.Drawing.Size(598, 76);
            this.EetProgress.TabIndex = 3;
            this.EetProgress.Value = 100;
            // 
            // DrinkButton
            // 
            this.DrinkButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DrinkButton.Location = new System.Drawing.Point(961, 110);
            this.DrinkButton.Name = "DrinkButton";
            this.DrinkButton.Size = new System.Drawing.Size(597, 78);
            this.DrinkButton.TabIndex = 4;
            this.DrinkButton.Text = "Drinken";
            this.DrinkButton.UseVisualStyleBackColor = true;
            this.DrinkButton.Click += new System.EventHandler(this.DrinkButton_Click);
            // 
            // EetButton
            // 
            this.EetButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EetButton.Location = new System.Drawing.Point(12, 110);
            this.EetButton.Name = "EetButton";
            this.EetButton.Size = new System.Drawing.Size(598, 78);
            this.EetButton.TabIndex = 5;
            this.EetButton.Text = "Eten";
            this.EetButton.UseVisualStyleBackColor = true;
            this.EetButton.Click += new System.EventHandler(this.EetButton_Click);
            // 
            // HealthLabel
            // 
            this.HealthLabel.AutoSize = true;
            this.HealthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HealthLabel.Location = new System.Drawing.Point(732, 712);
            this.HealthLabel.Name = "HealthLabel";
            this.HealthLabel.Size = new System.Drawing.Size(204, 73);
            this.HealthLabel.TabIndex = 6;
            this.HealthLabel.Text = "label1";
            // 
            // DrinkLabel
            // 
            this.DrinkLabel.AutoSize = true;
            this.DrinkLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DrinkLabel.Location = new System.Drawing.Point(1218, 47);
            this.DrinkLabel.Name = "DrinkLabel";
            this.DrinkLabel.Size = new System.Drawing.Size(79, 29);
            this.DrinkLabel.TabIndex = 7;
            this.DrinkLabel.Text = "label1";
            // 
            // ScoreLabel
            // 
            this.ScoreLabel.AutoSize = true;
            this.ScoreLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreLabel.Location = new System.Drawing.Point(763, 87);
            this.ScoreLabel.Name = "ScoreLabel";
            this.ScoreLabel.Size = new System.Drawing.Size(178, 37);
            this.ScoreLabel.TabIndex = 8;
            this.ScoreLabel.Text = "ScoreLabel";
            // 
            // EetLabel
            // 
            this.EetLabel.AutoSize = true;
            this.EetLabel.BackColor = System.Drawing.SystemColors.ControlLight;
            this.EetLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EetLabel.Location = new System.Drawing.Point(242, 56);
            this.EetLabel.Name = "EetLabel";
            this.EetLabel.Size = new System.Drawing.Size(79, 29);
            this.EetLabel.TabIndex = 9;
            this.EetLabel.Text = "label1";
            // 
            // HealthTimer
            // 
            this.HealthTimer.Interval = 600;
            // 
            // DrinkTimer
            // 
            this.DrinkTimer.Interval = 200;
            // 
            // EetTimer
            // 
            this.EetTimer.Interval = 350;
            // 
            // ScoreTimer
            // 
            this.ScoreTimer.Interval = 200;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1570, 817);
            this.Controls.Add(this.EetLabel);
            this.Controls.Add(this.ScoreLabel);
            this.Controls.Add(this.DrinkLabel);
            this.Controls.Add(this.HealthLabel);
            this.Controls.Add(this.EetButton);
            this.Controls.Add(this.DrinkButton);
            this.Controls.Add(this.EetProgress);
            this.Controls.Add(this.DrinkProgress);
            this.Controls.Add(this.Snorlex);
            this.Controls.Add(this.HealthProgress);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Snorlex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar HealthProgress;
        private System.Windows.Forms.PictureBox Snorlex;
        private System.Windows.Forms.ProgressBar DrinkProgress;
        private System.Windows.Forms.Button DrinkButton;
        private System.Windows.Forms.Button EetButton;
        private System.Windows.Forms.Label HealthLabel;
        private System.Windows.Forms.Label DrinkLabel;
        private System.Windows.Forms.Label ScoreLabel;
        private System.Windows.Forms.Label EetLabel;
        private System.Windows.Forms.Timer HealthTimer;
        private System.Windows.Forms.Timer DrinkTimer;
        private System.Windows.Forms.Timer EetTimer;
        private System.Windows.Forms.Timer ScoreTimer;
        private System.Windows.Forms.ProgressBar EetProgress;
    }
}

