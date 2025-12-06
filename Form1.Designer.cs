namespace MyTranslator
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
            cmbFrom = new ComboBox();
            cmbTo = new ComboBox();
            txtSource = new TextBox();
            txtTarget = new TextBox();
            btnTranslate = new Button();
            btnSpeak = new Button();
            SuspendLayout();
            // 
            // cmbFrom
            // 
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(3, 1);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(404, 28);
            cmbFrom.TabIndex = 0;
            // 
            // cmbTo
            // 
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(442, 1);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(356, 28);
            cmbTo.TabIndex = 1;
            // 
            // txtSource
            // 
            txtSource.Location = new Point(3, 82);
            txtSource.Multiline = true;
            txtSource.Name = "txtSource";
            txtSource.ScrollBars = ScrollBars.Vertical;
            txtSource.Size = new Size(404, 365);
            txtSource.TabIndex = 2;
            // 
            // txtTarget
            // 
            txtTarget.Location = new Point(442, 82);
            txtTarget.Multiline = true;
            txtTarget.Name = "txtTarget";
            txtTarget.ReadOnly = true;
            txtTarget.ScrollBars = ScrollBars.Vertical;
            txtTarget.Size = new Size(356, 365);
            txtTarget.TabIndex = 3;
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(313, 47);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(94, 29);
            btnTranslate.TabIndex = 4;
            btnTranslate.Text = "Çevir";
            btnTranslate.UseVisualStyleBackColor = true;
            btnTranslate.Click += btnTranslate_Click;
            // 
            // btnSpeak
            // 
            btnSpeak.Location = new Point(442, 47);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(94, 29);
            btnSpeak.TabIndex = 5;
            btnSpeak.Text = "🔊 Oku";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSpeak);
            Controls.Add(btnTranslate);
            Controls.Add(txtTarget);
            Controls.Add(txtSource);
            Controls.Add(cmbTo);
            Controls.Add(cmbFrom);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private TextBox txtSource;
        private TextBox txtTarget;
        private Button btnTranslate;
        private Button btnSpeak;
    }
}