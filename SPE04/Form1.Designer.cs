namespace SPE04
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
            btnIniciar = new Button();
            btnDetener = new Button();
            lblTiempo = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            txtSegundos = new TextBox();
            btnReiniciar = new Button();
            SuspendLayout();
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(115, 168);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(317, 168);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(75, 23);
            btnDetener.TabIndex = 1;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.Location = new Point(214, 76);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(19, 15);
            lblTiempo.TabIndex = 2;
            lblTiempo.Text = "10";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // txtSegundos
            // 
            txtSegundos.Location = new Point(179, 12);
            txtSegundos.Name = "txtSegundos";
            txtSegundos.Size = new Size(100, 23);
            txtSegundos.TabIndex = 3;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(224, 208);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(75, 23);
            btnReiniciar.TabIndex = 4;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(441, 243);
            Controls.Add(btnReiniciar);
            Controls.Add(txtSegundos);
            Controls.Add(lblTiempo);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Name = "Form1";
            Text = "Cuenta Regresiva";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIniciar;
        private Button btnDetener;
        private Label lblTiempo;
        private System.Windows.Forms.Timer timer1;
        private TextBox txtSegundos;
        private Button btnReiniciar;
    }
}
