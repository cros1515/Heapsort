namespace Heapsort
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblInput = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnMaxHeap = new System.Windows.Forms.Button();
            this.btnMinHeap = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblInput
            // 
            this.lblInput.AutoSize = true;
            this.lblInput.Location = new System.Drawing.Point(86, 48);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(276, 16);
            this.lblInput.TabIndex = 0;
            this.lblInput.Text = "INGRESE NUMEROS(seperados por coma):";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(368, 45);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(239, 22);
            this.txtInput.TabIndex = 1;
            this.txtInput.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnMaxHeap
            // 
            this.btnMaxHeap.Location = new System.Drawing.Point(96, 110);
            this.btnMaxHeap.Name = "btnMaxHeap";
            this.btnMaxHeap.Size = new System.Drawing.Size(169, 27);
            this.btnMaxHeap.TabIndex = 2;
            this.btnMaxHeap.Text = "Ordenar (Max Heap)";
            this.btnMaxHeap.UseVisualStyleBackColor = true;
            this.btnMaxHeap.Click += new System.EventHandler(this.btnMaxHeap_Click);
            // 
            // btnMinHeap
            // 
            this.btnMinHeap.Location = new System.Drawing.Point(335, 110);
            this.btnMinHeap.Name = "btnMinHeap";
            this.btnMinHeap.Size = new System.Drawing.Size(169, 27);
            this.btnMinHeap.TabIndex = 3;
            this.btnMinHeap.Text = "Ordenar (Min Heap)";
            this.btnMinHeap.UseVisualStyleBackColor = true;
            this.btnMinHeap.Click += new System.EventHandler(this.btnMinHeap_Click);
            // 
            // txtResultado
            // 
            this.txtResultado.Location = new System.Drawing.Point(96, 193);
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.Size = new System.Drawing.Size(408, 22);
            this.txtResultado.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnMinHeap);
            this.Controls.Add(this.btnMaxHeap);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblInput);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnMaxHeap;
        private System.Windows.Forms.Button btnMinHeap;
        private System.Windows.Forms.TextBox txtResultado;
    }
}

