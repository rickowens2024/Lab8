namespace Lab8
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.btnRandom = new System.Windows.Forms.Button();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblInput = new System.Windows.Forms.Label();
            this.grpDecorators = new System.Windows.Forms.GroupBox();
            this.chkDescending = new System.Windows.Forms.CheckBox();
            this.chkVisual = new System.Windows.Forms.CheckBox();
            this.chkConsole = new System.Windows.Forms.CheckBox();
            this.chkStats = new System.Windows.Forms.CheckBox();
            this.chkSort = new System.Windows.Forms.CheckBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.lblChain = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.picChart = new System.Windows.Forms.PictureBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.lblChart = new System.Windows.Forms.Label();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.grpDecorators.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChart)).BeginInit();
            this.SuspendLayout();
            //
            // grpInput
            //
            this.grpInput.Controls.Add(this.btnRandom);
            this.grpInput.Controls.Add(this.nudCount);
            this.grpInput.Controls.Add(this.lblCount);
            this.grpInput.Controls.Add(this.txtInput);
            this.grpInput.Controls.Add(this.lblInput);
            this.grpInput.Location = new System.Drawing.Point(12, 12);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(420, 135);
            this.grpInput.TabIndex = 0;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Масив чисел (NumberArray)";
            //
            // lblInput
            //
            this.lblInput.AutoSize = true;
            this.lblInput.Location = new System.Drawing.Point(10, 24);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(220, 15);
            this.lblInput.TabIndex = 0;
            this.lblInput.Text = "Цілі числа через пробіл або кому:";
            //
            // txtInput
            //
            this.txtInput.Location = new System.Drawing.Point(10, 44);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(400, 23);
            this.txtInput.TabIndex = 1;
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(10, 89);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(66, 15);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "Кількість:";
            //
            // nudCount
            //
            this.nudCount.Location = new System.Drawing.Point(85, 86);
            this.nudCount.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            this.nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(60, 23);
            this.nudCount.TabIndex = 3;
            this.nudCount.Value = new decimal(new int[] { 12, 0, 0, 0 });
            //
            // btnRandom
            //
            this.btnRandom.Location = new System.Drawing.Point(160, 83);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(180, 29);
            this.btnRandom.TabIndex = 4;
            this.btnRandom.Text = "Згенерувати випадково";
            this.btnRandom.UseVisualStyleBackColor = true;
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
            //
            // grpDecorators
            //
            this.grpDecorators.Controls.Add(this.chkDescending);
            this.grpDecorators.Controls.Add(this.chkVisual);
            this.grpDecorators.Controls.Add(this.chkConsole);
            this.grpDecorators.Controls.Add(this.chkStats);
            this.grpDecorators.Controls.Add(this.chkSort);
            this.grpDecorators.Location = new System.Drawing.Point(445, 12);
            this.grpDecorators.Name = "grpDecorators";
            this.grpDecorators.Size = new System.Drawing.Size(445, 135);
            this.grpDecorators.TabIndex = 1;
            this.grpDecorators.TabStop = false;
            this.grpDecorators.Text = "Декоратори (застосовуються зверху вниз)";
            //
            // chkSort
            //
            this.chkSort.AutoSize = true;
            this.chkSort.Location = new System.Drawing.Point(12, 24);
            this.chkSort.Name = "chkSort";
            this.chkSort.Size = new System.Drawing.Size(200, 19);
            this.chkSort.TabIndex = 0;
            this.chkSort.Text = "SortDecorator — сортування";
            this.chkSort.UseVisualStyleBackColor = true;
            this.chkSort.CheckedChanged += new System.EventHandler(this.chkSort_CheckedChanged);
            //
            // chkDescending
            //
            this.chkDescending.AutoSize = true;
            this.chkDescending.Enabled = false;
            this.chkDescending.Location = new System.Drawing.Point(290, 24);
            this.chkDescending.Name = "chkDescending";
            this.chkDescending.Size = new System.Drawing.Size(105, 19);
            this.chkDescending.TabIndex = 1;
            this.chkDescending.Text = "за спаданням";
            this.chkDescending.UseVisualStyleBackColor = true;
            //
            // chkStats
            //
            this.chkStats.AutoSize = true;
            this.chkStats.Location = new System.Drawing.Point(12, 50);
            this.chkStats.Name = "chkStats";
            this.chkStats.Size = new System.Drawing.Size(230, 19);
            this.chkStats.TabIndex = 2;
            this.chkStats.Text = "StatisticsDecorator — статистика";
            this.chkStats.UseVisualStyleBackColor = true;
            //
            // chkConsole
            //
            this.chkConsole.AutoSize = true;
            this.chkConsole.Checked = true;
            this.chkConsole.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkConsole.Location = new System.Drawing.Point(12, 76);
            this.chkConsole.Name = "chkConsole";
            this.chkConsole.Size = new System.Drawing.Size(290, 19);
            this.chkConsole.TabIndex = 3;
            this.chkConsole.Text = "ConsoleOutputDecorator — вивід у консоль";
            this.chkConsole.UseVisualStyleBackColor = true;
            //
            // chkVisual
            //
            this.chkVisual.AutoSize = true;
            this.chkVisual.Checked = true;
            this.chkVisual.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkVisual.Location = new System.Drawing.Point(12, 102);
            this.chkVisual.Name = "chkVisual";
            this.chkVisual.Size = new System.Drawing.Size(280, 19);
            this.chkVisual.TabIndex = 4;
            this.chkVisual.Text = "VisualOutputDecorator — вивід у вікно";
            this.chkVisual.UseVisualStyleBackColor = true;
            //
            // btnShow
            //
            this.btnShow.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnShow.Location = new System.Drawing.Point(12, 158);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(150, 34);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Показати";
            this.btnShow.UseVisualStyleBackColor = true;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            //
            // lblChain
            //
            this.lblChain.AutoEllipsis = true;
            this.lblChain.Location = new System.Drawing.Point(175, 160);
            this.lblChain.Name = "lblChain";
            this.lblChain.Size = new System.Drawing.Size(715, 30);
            this.lblChain.TabIndex = 3;
            this.lblChain.Text = "Ланцюжок: —";
            this.lblChain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOutput
            //
            this.lblOutput.AutoSize = true;
            this.lblOutput.Location = new System.Drawing.Point(12, 205);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(120, 15);
            this.lblOutput.TabIndex = 4;
            this.lblOutput.Text = "Текстовий вивід:";
            //
            // txtOutput
            //
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtOutput.Location = new System.Drawing.Point(12, 225);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(420, 330);
            this.txtOutput.TabIndex = 5;
            //
            // lblChart
            //
            this.lblChart.AutoSize = true;
            this.lblChart.Location = new System.Drawing.Point(445, 205);
            this.lblChart.Name = "lblChart";
            this.lblChart.Size = new System.Drawing.Size(70, 15);
            this.lblChart.TabIndex = 6;
            this.lblChart.Text = "Діаграма:";
            //
            // picChart
            //
            this.picChart.BackColor = System.Drawing.Color.White;
            this.picChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picChart.Location = new System.Drawing.Point(445, 225);
            this.picChart.Name = "picChart";
            this.picChart.Size = new System.Drawing.Size(445, 330);
            this.picChart.TabIndex = 7;
            this.picChart.TabStop = false;
            //
            // Form1
            //
            this.AcceptButton = this.btnShow;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 570);
            this.Controls.Add(this.picChart);
            this.Controls.Add(this.lblChart);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.lblChain);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.grpDecorators);
            this.Controls.Add(this.grpInput);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторна 8 — патерн «Декоратор» для масиву чисел";
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.grpDecorators.ResumeLayout(false);
            this.grpDecorators.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.GroupBox grpDecorators;
        private System.Windows.Forms.CheckBox chkSort;
        private System.Windows.Forms.CheckBox chkDescending;
        private System.Windows.Forms.CheckBox chkStats;
        private System.Windows.Forms.CheckBox chkConsole;
        private System.Windows.Forms.CheckBox chkVisual;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label lblChain;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblChart;
        private System.Windows.Forms.PictureBox picChart;
    }
}
