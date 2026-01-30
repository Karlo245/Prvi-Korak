namespace ZadatakPadatak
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
            Tekst = new TextBox();
            Lista = new ListBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // Tekst
            // 
            Tekst.Location = new Point(143, 70);
            Tekst.Name = "Tekst";
            Tekst.Size = new Size(454, 23);
            Tekst.TabIndex = 0;
            Tekst.TextChanged += Tekst_TextChanged;
            // 
            // Lista
            // 
            Lista.FormattingEnabled = true;
            Lista.ItemHeight = 15;
            Lista.Location = new Point(143, 99);
            Lista.Name = "Lista";
            Lista.Size = new Size(454, 319);
            Lista.TabIndex = 1;
            Lista.SelectedIndexChanged += Lista_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(621, 99);
            button1.Name = "button1";
            button1.Size = new Size(167, 319);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(Lista);
            Controls.Add(Tekst);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Tekst;
        private ListBox Lista;
        private Button button1;
    }
}
