namespace pedido_namoro
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            labelTitulo = new System.Windows.Forms.Label(); buttonSim = new System.Windows.Forms.Button(); buttonNao = new System.Windows.Forms.Button(); SuspendLayout();
            labelTitulo.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold); labelTitulo.Location = new System.Drawing.Point(45, 48); labelTitulo.Size = new System.Drawing.Size(510, 58); labelTitulo.Text = "Quer namorar comigo?"; labelTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; labelTitulo.TabStop = false;
            buttonSim.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold); buttonSim.Location = new System.Drawing.Point(155, 290); buttonSim.Size = new System.Drawing.Size(130, 48); buttonSim.Text = "Sim"; buttonSim.TabIndex = 0; buttonSim.UseVisualStyleBackColor = true; buttonSim.Click += new System.EventHandler(buttonSim_Click);
            buttonNao.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold); buttonNao.Location = new System.Drawing.Point(315, 290); buttonNao.Size = new System.Drawing.Size(130, 48); buttonNao.Text = "Nao"; buttonNao.TabIndex = 1; buttonNao.UseVisualStyleBackColor = true; buttonNao.MouseEnter += new System.EventHandler(buttonNao_MouseEnter); buttonNao.MouseMove += new System.Windows.Forms.MouseEventHandler(buttonNao_MouseMove);
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F); AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; BackColor = System.Drawing.SystemColors.Window; ClientSize = new System.Drawing.Size(600, 390); Controls.Add(buttonNao); Controls.Add(buttonSim); Controls.Add(labelTitulo); FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle; MaximizeBox = false; Name = "Form1"; StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen; Text = "Quer namorar comigo?"; ResumeLayout(false);
        }
        private System.Windows.Forms.Label labelTitulo; private System.Windows.Forms.Button buttonSim; private System.Windows.Forms.Button buttonNao;
    }
}
