namespace Praktik
{
    partial class Metod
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
            this.PolDel = new System.Windows.Forms.Button();
            this.Hord = new System.Windows.Forms.Button();
            this.Nyton = new System.Windows.Forms.Button();
            this.Iteraction = new System.Windows.Forms.Button();
            this.Onas = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // PolDel
            // 
            this.PolDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PolDel.Location = new System.Drawing.Point(12, 12);
            this.PolDel.Name = "PolDel";
            this.PolDel.Size = new System.Drawing.Size(296, 46);
            this.PolDel.TabIndex = 0;
            this.PolDel.Text = "Метод половинного деления";
            this.PolDel.UseVisualStyleBackColor = true;
            this.PolDel.Click += new System.EventHandler(this.PolDel_Click);
            // 
            // Hord
            // 
            this.Hord.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Hord.Location = new System.Drawing.Point(12, 64);
            this.Hord.Name = "Hord";
            this.Hord.Size = new System.Drawing.Size(296, 46);
            this.Hord.TabIndex = 1;
            this.Hord.Text = "Метод хорд";
            this.Hord.UseVisualStyleBackColor = true;

            // 
            // Nyton
            // 
            this.Nyton.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Nyton.Location = new System.Drawing.Point(12, 116);
            this.Nyton.Name = "Nyton";
            this.Nyton.Size = new System.Drawing.Size(296, 46);
            this.Nyton.TabIndex = 2;
            this.Nyton.Text = "Метод Ньютона";
            this.Nyton.UseVisualStyleBackColor = true;
            this.Nyton.Click += new System.EventHandler(this.Nyton_Click);
            // 
            // Iteraction
            // 
            this.Iteraction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Iteraction.Location = new System.Drawing.Point(12, 168);
            this.Iteraction.Name = "Iteraction";
            this.Iteraction.Size = new System.Drawing.Size(296, 46);
            this.Iteraction.TabIndex = 3;
            this.Iteraction.Text = "Метод итеракций";
            this.Iteraction.UseVisualStyleBackColor = true;

            // 
            // Onas
            // 
            this.Onas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Onas.Location = new System.Drawing.Point(12, 220);
            this.Onas.Name = "Onas";
            this.Onas.Size = new System.Drawing.Size(95, 37);
            this.Onas.TabIndex = 4;
            this.Onas.Text = "О нас";
            this.Onas.UseVisualStyleBackColor = true;
            this.Onas.Click += new System.EventHandler(this.Onas_Click);
            // 
            // Back
            // 
            this.Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Back.Location = new System.Drawing.Point(213, 220);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(95, 37);
            this.Back.TabIndex = 5;
            this.Back.Text = "Назад";
            this.Back.UseVisualStyleBackColor = true;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // Metod
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(320, 268);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.Onas);
            this.Controls.Add(this.Iteraction);
            this.Controls.Add(this.Nyton);
            this.Controls.Add(this.Hord);
            this.Controls.Add(this.PolDel);
            this.Name = "Metod";
            this.Text = "Выберите метод";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button PolDel;
        private System.Windows.Forms.Button Hord;
        private System.Windows.Forms.Button Nyton;
        private System.Windows.Forms.Button Iteraction;
        private System.Windows.Forms.Button Onas;
        private System.Windows.Forms.Button Back;
    }
}