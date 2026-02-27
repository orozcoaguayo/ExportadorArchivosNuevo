namespace ExportadorArchivosNuevo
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
            this.dgvPersonas = new System.Windows.Forms.DataGridView();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.btnCargar = new System.Windows.Forms.Button();
            this.btnTXT1 = new System.Windows.Forms.Button();
            this.btnCSV1 = new System.Windows.Forms.Button();
            this.btnJSON1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTXT2 = new System.Windows.Forms.Button();
            this.btnCSV2 = new System.Windows.Forms.Button();
            this.btnJSON2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPersonas
            // 
            this.dgvPersonas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonas.Location = new System.Drawing.Point(12, 118);
            this.dgvPersonas.Name = "dgvPersonas";
            this.dgvPersonas.Size = new System.Drawing.Size(407, 276);
            this.dgvPersonas.TabIndex = 0;
            // 
            // dgvProductos
            // 
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(507, 118);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.Size = new System.Drawing.Size(443, 276);
            this.dgvProductos.TabIndex = 1;
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(12, 22);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(75, 23);
            this.btnCargar.TabIndex = 2;
            this.btnCargar.Text = "CARGAR";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // btnTXT1
            // 
            this.btnTXT1.Location = new System.Drawing.Point(12, 420);
            this.btnTXT1.Name = "btnTXT1";
            this.btnTXT1.Size = new System.Drawing.Size(107, 23);
            this.btnTXT1.TabIndex = 3;
            this.btnTXT1.Text = "Exportar TXT";
            this.btnTXT1.UseVisualStyleBackColor = true;
            this.btnTXT1.Click += new System.EventHandler(this.btnTXT1_Click);
            // 
            // btnCSV1
            // 
            this.btnCSV1.Location = new System.Drawing.Point(148, 420);
            this.btnCSV1.Name = "btnCSV1";
            this.btnCSV1.Size = new System.Drawing.Size(96, 23);
            this.btnCSV1.TabIndex = 4;
            this.btnCSV1.Text = "Exportar CSV";
            this.btnCSV1.UseVisualStyleBackColor = true;
            this.btnCSV1.Click += new System.EventHandler(this.btnCSV1_Click);
            // 
            // btnJSON1
            // 
            this.btnJSON1.Location = new System.Drawing.Point(288, 420);
            this.btnJSON1.Name = "btnJSON1";
            this.btnJSON1.Size = new System.Drawing.Size(108, 23);
            this.btnJSON1.TabIndex = 5;
            this.btnJSON1.Text = "Exportar JSON";
            this.btnJSON1.UseVisualStyleBackColor = true;
            this.btnJSON1.Click += new System.EventHandler(this.btnJSON1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "PERSONAS";
            // 
            // btnTXT2
            // 
            this.btnTXT2.Location = new System.Drawing.Point(594, 89);
            this.btnTXT2.Name = "btnTXT2";
            this.btnTXT2.Size = new System.Drawing.Size(107, 23);
            this.btnTXT2.TabIndex = 7;
            this.btnTXT2.Text = "Exportar TXT";
            this.btnTXT2.UseVisualStyleBackColor = true;
            this.btnTXT2.Click += new System.EventHandler(this.btnTXT2_Click);
            // 
            // btnCSV2
            // 
            this.btnCSV2.Location = new System.Drawing.Point(717, 89);
            this.btnCSV2.Name = "btnCSV2";
            this.btnCSV2.Size = new System.Drawing.Size(96, 23);
            this.btnCSV2.TabIndex = 8;
            this.btnCSV2.Text = "Exportar CSV";
            this.btnCSV2.UseVisualStyleBackColor = true;
            this.btnCSV2.Click += new System.EventHandler(this.btnCSV2_Click);
            // 
            // btnJSON2
            // 
            this.btnJSON2.Location = new System.Drawing.Point(831, 89);
            this.btnJSON2.Name = "btnJSON2";
            this.btnJSON2.Size = new System.Drawing.Size(108, 23);
            this.btnJSON2.TabIndex = 9;
            this.btnJSON2.Text = "Exportar JSON";
            this.btnJSON2.UseVisualStyleBackColor = true;
            this.btnJSON2.Click += new System.EventHandler(this.btnJSON2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(504, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "PRODUCTOS";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 520);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnJSON2);
            this.Controls.Add(this.btnCSV2);
            this.Controls.Add(this.btnTXT2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnJSON1);
            this.Controls.Add(this.btnCSV1);
            this.Controls.Add(this.btnTXT1);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.dgvProductos);
            this.Controls.Add(this.dgvPersonas);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPersonas;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Button btnTXT1;
        private System.Windows.Forms.Button btnCSV1;
        private System.Windows.Forms.Button btnJSON1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTXT2;
        private System.Windows.Forms.Button btnCSV2;
        private System.Windows.Forms.Button btnJSON2;
        private System.Windows.Forms.Label label2;
    }
}

