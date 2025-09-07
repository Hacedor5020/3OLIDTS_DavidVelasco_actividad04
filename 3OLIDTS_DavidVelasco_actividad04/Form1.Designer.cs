namespace _3OLIDTS_DavidVelasco_actividad04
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
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario.</param>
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
        /// Método necesario para admitir el Diseñador. 
        /// No se puede modificar el contenido con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.LNombre = new System.Windows.Forms.Label();
            this.Lapellidos = new System.Windows.Forms.Label();
            this.Ltelefono = new System.Windows.Forms.Label();
            this.Lestatura = new System.Windows.Forms.Label();
            this.Ledad = new System.Windows.Forms.Label();
            this.tbnombre = new System.Windows.Forms.TextBox();
            this.tbapellidos = new System.Windows.Forms.TextBox();
            this.tbtelefono = new System.Windows.Forms.TextBox();
            this.tbestatura = new System.Windows.Forms.TextBox();
            this.tbedad = new System.Windows.Forms.TextBox();
            this.rbmasculino = new System.Windows.Forms.RadioButton();
            this.rbfemenino = new System.Windows.Forms.RadioButton();
            this.btguardar = new System.Windows.Forms.Button();
            this.btlimpiar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // LNombre
            // 
            this.LNombre.AutoSize = true;
            this.LNombre.Location = new System.Drawing.Point(30, 30);
            this.LNombre.Name = "LNombre";
            this.LNombre.Size = new System.Drawing.Size(54, 15);
            this.LNombre.TabIndex = 0;
            this.LNombre.Text = "Nombre:";
            this.LNombre.Click += new System.EventHandler(this.LNombre_Click);
            // 
            // Lapellidos
            // 
            this.Lapellidos.AutoSize = true;
            this.Lapellidos.Location = new System.Drawing.Point(30, 70);
            this.Lapellidos.Name = "Lapellidos";
            this.Lapellidos.Size = new System.Drawing.Size(59, 15);
            this.Lapellidos.TabIndex = 1;
            this.Lapellidos.Text = "Apellidos:";
            this.Lapellidos.Click += new System.EventHandler(this.Lapellidos_Click);
            // 
            // Ltelefono
            // 
            this.Ltelefono.AutoSize = true;
            this.Ltelefono.Location = new System.Drawing.Point(30, 110);
            this.Ltelefono.Name = "Ltelefono";
            this.Ltelefono.Size = new System.Drawing.Size(55, 15);
            this.Ltelefono.TabIndex = 2;
            this.Ltelefono.Text = "Teléfono:";
            this.Ltelefono.Click += new System.EventHandler(this.Ltelefono_Click);
            // 
            // Lestatura
            // 
            this.Lestatura.AutoSize = true;
            this.Lestatura.Location = new System.Drawing.Point(30, 150);
            this.Lestatura.Name = "Lestatura";
            this.Lestatura.Size = new System.Drawing.Size(52, 15);
            this.Lestatura.TabIndex = 3;
            this.Lestatura.Text = "Estatura:";
            this.Lestatura.Click += new System.EventHandler(this.Lestatura_Click);
            // 
            // Ledad
            // 
            this.Ledad.AutoSize = true;
            this.Ledad.Location = new System.Drawing.Point(30, 190);
            this.Ledad.Name = "Ledad";
            this.Ledad.Size = new System.Drawing.Size(36, 15);
            this.Ledad.TabIndex = 4;
            this.Ledad.Text = "Edad:";
            this.Ledad.Click += new System.EventHandler(this.Ledad_Click);
            // 
            // tbnombre
            // 
            this.tbnombre.Location = new System.Drawing.Point(120, 27);
            this.tbnombre.Name = "tbnombre";
            this.tbnombre.Size = new System.Drawing.Size(200, 23);
            this.tbnombre.TabIndex = 5;
            this.tbnombre.TextChanged += new System.EventHandler(this.tbnombre_TextChanged);
            // 
            // tbapellidos
            // 
            this.tbapellidos.Location = new System.Drawing.Point(120, 67);
            this.tbapellidos.Name = "tbapellidos";
            this.tbapellidos.Size = new System.Drawing.Size(200, 23);
            this.tbapellidos.TabIndex = 6;
            this.tbapellidos.TextChanged += new System.EventHandler(this.tbapellidos_TextChanged);
            // 
            // tbtelefono
            // 
            this.tbtelefono.Location = new System.Drawing.Point(120, 107);
            this.tbtelefono.Name = "tbtelefono";
            this.tbtelefono.Size = new System.Drawing.Size(200, 23);
            this.tbtelefono.TabIndex = 7;
            this.tbtelefono.TextChanged += new System.EventHandler(this.tbtelefono_TextChanged);
            // 
            // tbestatura
            // 
            this.tbestatura.Location = new System.Drawing.Point(120, 147);
            this.tbestatura.Name = "tbestatura";
            this.tbestatura.Size = new System.Drawing.Size(200, 23);
            this.tbestatura.TabIndex = 8;
            this.tbestatura.TextChanged += new System.EventHandler(this.tbestatura_TextChanged);
            // 
            // tbedad
            // 
            this.tbedad.Location = new System.Drawing.Point(120, 187);
            this.tbedad.Name = "tbedad";
            this.tbedad.Size = new System.Drawing.Size(200, 23);
            this.tbedad.TabIndex = 9;
            this.tbedad.TextChanged += new System.EventHandler(this.tbedad_TextChanged);
            // 
            // rbmasculino
            // 
            this.rbmasculino.AutoSize = true;
            this.rbmasculino.Location = new System.Drawing.Point(120, 227);
            this.rbmasculino.Name = "rbmasculino";
            this.rbmasculino.Size = new System.Drawing.Size(80, 19);
            this.rbmasculino.TabIndex = 10;
            this.rbmasculino.TabStop = true;
            this.rbmasculino.Text = "Masculino";
            this.rbmasculino.UseVisualStyleBackColor = true;
            this.rbmasculino.CheckedChanged += new System.EventHandler(this.Rbmasculino_CheckedChanged);
            // 
            // rbfemenino
            // 
            this.rbfemenino.AutoSize = true;
            this.rbfemenino.Location = new System.Drawing.Point(220, 227);
            this.rbfemenino.Name = "rbfemenino";
            this.rbfemenino.Size = new System.Drawing.Size(78, 19);
            this.rbfemenino.TabIndex = 11;
            this.rbfemenino.TabStop = true;
            this.rbfemenino.Text = "Femenino";
            this.rbfemenino.UseVisualStyleBackColor = true;
            this.rbfemenino.CheckedChanged += new System.EventHandler(this.Rbfemenino_CheckedChanged);
            // 
            // btguardar
            // 
            this.btguardar.Location = new System.Drawing.Point(120, 270);
            this.btguardar.Name = "btguardar";
            this.btguardar.Size = new System.Drawing.Size(90, 30);
            this.btguardar.TabIndex = 12;
            this.btguardar.Text = "Guardar";
            this.btguardar.UseVisualStyleBackColor = true;
            this.btguardar.Click += new System.EventHandler(this.btguardar_Click);
            // 
            // btlimpiar
            // 
            this.btlimpiar.Location = new System.Drawing.Point(230, 270);
            this.btlimpiar.Name = "btlimpiar";
            this.btlimpiar.Size = new System.Drawing.Size(90, 30);
            this.btlimpiar.TabIndex = 13;
            this.btlimpiar.Text = "Limpiar";
            this.btlimpiar.UseVisualStyleBackColor = true;
            this.btlimpiar.Click += new System.EventHandler(this.btlimpiar_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 330);
            this.Controls.Add(this.btlimpiar);
            this.Controls.Add(this.btguardar);
            this.Controls.Add(this.rbfemenino);
            this.Controls.Add(this.rbmasculino);
            this.Controls.Add(this.tbedad);
            this.Controls.Add(this.tbestatura);
            this.Controls.Add(this.tbtelefono);
            this.Controls.Add(this.tbapellidos);
            this.Controls.Add(this.tbnombre);
            this.Controls.Add(this.Ledad);
            this.Controls.Add(this.Lestatura);
            this.Controls.Add(this.Ltelefono);
            this.Controls.Add(this.Lapellidos);
            this.Controls.Add(this.LNombre);
            this.Name = "Form1";
            this.Text = "Registro de Datos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LNombre;
        private System.Windows.Forms.Label Lapellidos;
        private System.Windows.Forms.Label Ltelefono;
        private System.Windows.Forms.Label Lestatura;
        private System.Windows.Forms.Label Ledad;
        private System.Windows.Forms.TextBox tbnombre;
        private System.Windows.Forms.TextBox tbapellidos;
        private System.Windows.Forms.TextBox tbtelefono;
        private System.Windows.Forms.TextBox tbestatura;
        private System.Windows.Forms.TextBox tbedad;
        private System.Windows.Forms.RadioButton rbmasculino;
        private System.Windows.Forms.RadioButton rbfemenino;
        private System.Windows.Forms.Button btguardar;
        private System.Windows.Forms.Button btlimpiar;
    }
}
