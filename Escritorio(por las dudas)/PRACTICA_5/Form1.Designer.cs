namespace PRACTICA_5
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
            this.btn_INSERTAR = new System.Windows.Forms.Button();
            this.btn_MODIFICAR = new System.Windows.Forms.Button();
            this.btn_ELIMINAR = new System.Windows.Forms.Button();
            this.btn_BUSCAR = new System.Windows.Forms.Button();
            this.txt_PRODUCTO = new System.Windows.Forms.TextBox();
            this.txt_INGRESE_PRODUCTO = new System.Windows.Forms.TextBox();
            this.txt_CANTIDAD = new System.Windows.Forms.TextBox();
            this.txt_CODIGO = new System.Windows.Forms.TextBox();
            this.lbl_CODIGO = new System.Windows.Forms.Label();
            this.lbl_PRODUCTO = new System.Windows.Forms.Label();
            this.lbl_CANTIDAD = new System.Windows.Forms.Label();
            this.lbl_INGRESE_PRODUCTO = new System.Windows.Forms.Label();
            this.txt_PRECIO = new System.Windows.Forms.TextBox();
            this.lbl_PRECIO = new System.Windows.Forms.Label();
            this.btn_PRODUCTOS_ALMACENADOS = new System.Windows.Forms.Button();
            this.txt_TOTAL = new System.Windows.Forms.TextBox();
            this.lbl_PRECIO_TOTAL = new System.Windows.Forms.Label();
            this.dgv_CUADRO_GRIS = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CUADRO_GRIS)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_INSERTAR
            // 
            this.btn_INSERTAR.Location = new System.Drawing.Point(94, 152);
            this.btn_INSERTAR.Name = "btn_INSERTAR";
            this.btn_INSERTAR.Size = new System.Drawing.Size(75, 23);
            this.btn_INSERTAR.TabIndex = 0;
            this.btn_INSERTAR.Text = "INSERTAR";
            this.btn_INSERTAR.UseVisualStyleBackColor = true;
            this.btn_INSERTAR.Click += new System.EventHandler(this.btn_INSERTAR_Click);
            // 
            // btn_MODIFICAR
            // 
            this.btn_MODIFICAR.Location = new System.Drawing.Point(175, 152);
            this.btn_MODIFICAR.Name = "btn_MODIFICAR";
            this.btn_MODIFICAR.Size = new System.Drawing.Size(75, 23);
            this.btn_MODIFICAR.TabIndex = 1;
            this.btn_MODIFICAR.Text = "MODIFICAR";
            this.btn_MODIFICAR.UseVisualStyleBackColor = true;
            this.btn_MODIFICAR.Click += new System.EventHandler(this.btn_MODIFICAR_Click);
            // 
            // btn_ELIMINAR
            // 
            this.btn_ELIMINAR.Location = new System.Drawing.Point(256, 152);
            this.btn_ELIMINAR.Name = "btn_ELIMINAR";
            this.btn_ELIMINAR.Size = new System.Drawing.Size(75, 23);
            this.btn_ELIMINAR.TabIndex = 2;
            this.btn_ELIMINAR.Text = "ELIMINAR";
            this.btn_ELIMINAR.UseVisualStyleBackColor = true;
            this.btn_ELIMINAR.Click += new System.EventHandler(this.btn_ELIMINAR_Click);
            // 
            // btn_BUSCAR
            // 
            this.btn_BUSCAR.Location = new System.Drawing.Point(627, 154);
            this.btn_BUSCAR.Name = "btn_BUSCAR";
            this.btn_BUSCAR.Size = new System.Drawing.Size(75, 23);
            this.btn_BUSCAR.TabIndex = 3;
            this.btn_BUSCAR.Text = "BUSCAR";
            this.btn_BUSCAR.UseVisualStyleBackColor = true;
            this.btn_BUSCAR.Click += new System.EventHandler(this.btn_BUSCAR_Click);
            // 
            // txt_PRODUCTO
            // 
            this.txt_PRODUCTO.Location = new System.Drawing.Point(231, 73);
            this.txt_PRODUCTO.Name = "txt_PRODUCTO";
            this.txt_PRODUCTO.Size = new System.Drawing.Size(390, 20);
            this.txt_PRODUCTO.TabIndex = 4;
            // 
            // txt_INGRESE_PRODUCTO
            // 
            this.txt_INGRESE_PRODUCTO.Location = new System.Drawing.Point(521, 154);
            this.txt_INGRESE_PRODUCTO.Name = "txt_INGRESE_PRODUCTO";
            this.txt_INGRESE_PRODUCTO.Size = new System.Drawing.Size(100, 20);
            this.txt_INGRESE_PRODUCTO.TabIndex = 5;
            // 
            // txt_CANTIDAD
            // 
            this.txt_CANTIDAD.Location = new System.Drawing.Point(231, 99);
            this.txt_CANTIDAD.MaxLength = 5;
            this.txt_CANTIDAD.Name = "txt_CANTIDAD";
            this.txt_CANTIDAD.Size = new System.Drawing.Size(158, 20);
            this.txt_CANTIDAD.TabIndex = 6;
            this.txt_CANTIDAD.TextChanged += new System.EventHandler(this.txt_CANTIDAD_TextChanged);
            // 
            // txt_CODIGO
            // 
            this.txt_CODIGO.Location = new System.Drawing.Point(231, 47);
            this.txt_CODIGO.Name = "txt_CODIGO";
            this.txt_CODIGO.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txt_CODIGO.Size = new System.Drawing.Size(158, 20);
            this.txt_CODIGO.TabIndex = 7;
            this.txt_CODIGO.TextChanged += new System.EventHandler(this.txt_CODIGO_TextChanged);
            // 
            // lbl_CODIGO
            // 
            this.lbl_CODIGO.AutoSize = true;
            this.lbl_CODIGO.Location = new System.Drawing.Point(176, 50);
            this.lbl_CODIGO.Name = "lbl_CODIGO";
            this.lbl_CODIGO.Size = new System.Drawing.Size(49, 13);
            this.lbl_CODIGO.TabIndex = 8;
            this.lbl_CODIGO.Text = "CODIGO";
            // 
            // lbl_PRODUCTO
            // 
            this.lbl_PRODUCTO.AutoSize = true;
            this.lbl_PRODUCTO.Location = new System.Drawing.Point(157, 76);
            this.lbl_PRODUCTO.Name = "lbl_PRODUCTO";
            this.lbl_PRODUCTO.Size = new System.Drawing.Size(68, 13);
            this.lbl_PRODUCTO.TabIndex = 9;
            this.lbl_PRODUCTO.Text = "PRODUCTO";
            // 
            // lbl_CANTIDAD
            // 
            this.lbl_CANTIDAD.AutoSize = true;
            this.lbl_CANTIDAD.Location = new System.Drawing.Point(163, 102);
            this.lbl_CANTIDAD.Name = "lbl_CANTIDAD";
            this.lbl_CANTIDAD.Size = new System.Drawing.Size(62, 13);
            this.lbl_CANTIDAD.TabIndex = 10;
            this.lbl_CANTIDAD.Text = "CANTIDAD";
            // 
            // lbl_INGRESE_PRODUCTO
            // 
            this.lbl_INGRESE_PRODUCTO.AutoSize = true;
            this.lbl_INGRESE_PRODUCTO.Location = new System.Drawing.Point(396, 159);
            this.lbl_INGRESE_PRODUCTO.Name = "lbl_INGRESE_PRODUCTO";
            this.lbl_INGRESE_PRODUCTO.Size = new System.Drawing.Size(119, 13);
            this.lbl_INGRESE_PRODUCTO.TabIndex = 11;
            this.lbl_INGRESE_PRODUCTO.Text = "INGRESE PRODUCTO";
            // 
            // txt_PRECIO
            // 
            this.txt_PRECIO.Location = new System.Drawing.Point(521, 103);
            this.txt_PRECIO.Name = "txt_PRECIO";
            this.txt_PRECIO.Size = new System.Drawing.Size(100, 20);
            this.txt_PRECIO.TabIndex = 13;
            // 
            // lbl_PRECIO
            // 
            this.lbl_PRECIO.AutoSize = true;
            this.lbl_PRECIO.Location = new System.Drawing.Point(413, 106);
            this.lbl_PRECIO.Name = "lbl_PRECIO";
            this.lbl_PRECIO.Size = new System.Drawing.Size(102, 13);
            this.lbl_PRECIO.TabIndex = 14;
            this.lbl_PRECIO.Text = "PRECIO UNITARIO";
            // 
            // btn_PRODUCTOS_ALMACENADOS
            // 
            this.btn_PRODUCTOS_ALMACENADOS.Location = new System.Drawing.Point(521, 40);
            this.btn_PRODUCTOS_ALMACENADOS.Name = "btn_PRODUCTOS_ALMACENADOS";
            this.btn_PRODUCTOS_ALMACENADOS.Size = new System.Drawing.Size(181, 23);
            this.btn_PRODUCTOS_ALMACENADOS.TabIndex = 15;
            this.btn_PRODUCTOS_ALMACENADOS.Text = "PRODUCTOS ALMACENADOS";
            this.btn_PRODUCTOS_ALMACENADOS.UseVisualStyleBackColor = true;
            this.btn_PRODUCTOS_ALMACENADOS.Click += new System.EventHandler(this.btn_PRODUCTOS_ALMACENADOS_Click_1);
            // 
            // txt_TOTAL
            // 
            this.txt_TOTAL.Location = new System.Drawing.Point(521, 130);
            this.txt_TOTAL.Name = "txt_TOTAL";
            this.txt_TOTAL.Size = new System.Drawing.Size(100, 20);
            this.txt_TOTAL.TabIndex = 16;
            // 
            // lbl_PRECIO_TOTAL
            // 
            this.lbl_PRECIO_TOTAL.AutoSize = true;
            this.lbl_PRECIO_TOTAL.Location = new System.Drawing.Point(413, 130);
            this.lbl_PRECIO_TOTAL.Name = "lbl_PRECIO_TOTAL";
            this.lbl_PRECIO_TOTAL.Size = new System.Drawing.Size(85, 13);
            this.lbl_PRECIO_TOTAL.TabIndex = 17;
            this.lbl_PRECIO_TOTAL.Text = "PRECIO TOTAL";
            // 
            // dgv_CUADRO_GRIS
            // 
            this.dgv_CUADRO_GRIS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_CUADRO_GRIS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colProducto,
            this.colPrecio,
            this.colCantidad,
            this.colTotal});
            this.dgv_CUADRO_GRIS.Location = new System.Drawing.Point(94, 203);
            this.dgv_CUADRO_GRIS.Name = "dgv_CUADRO_GRIS";
            this.dgv_CUADRO_GRIS.Size = new System.Drawing.Size(541, 203);
            this.dgv_CUADRO_GRIS.TabIndex = 19;
            this.dgv_CUADRO_GRIS.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CUADRO_GRIS_CellClick_1);
            // 
            // colCodigo
            // 
            this.colCodigo.HeaderText = "CÓDIGO";
            this.colCodigo.Name = "colCodigo";
            // 
            // colProducto
            // 
            this.colProducto.HeaderText = "PRODUCTO";
            this.colProducto.Name = "colProducto";
            // 
            // colPrecio
            // 
            this.colPrecio.HeaderText = "PRECIO UNITARIO";
            this.colPrecio.Name = "colPrecio";
            // 
            // colCantidad
            // 
            this.colCantidad.HeaderText = "CANTIDAD";
            this.colCantidad.Name = "colCantidad";
            // 
            // colTotal
            // 
            this.colTotal.HeaderText = "PRECIO TOTAL";
            this.colTotal.Name = "colTotal";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgv_CUADRO_GRIS);
            this.Controls.Add(this.lbl_PRECIO_TOTAL);
            this.Controls.Add(this.txt_TOTAL);
            this.Controls.Add(this.btn_PRODUCTOS_ALMACENADOS);
            this.Controls.Add(this.lbl_PRECIO);
            this.Controls.Add(this.txt_PRECIO);
            this.Controls.Add(this.lbl_INGRESE_PRODUCTO);
            this.Controls.Add(this.lbl_CANTIDAD);
            this.Controls.Add(this.lbl_PRODUCTO);
            this.Controls.Add(this.lbl_CODIGO);
            this.Controls.Add(this.txt_CODIGO);
            this.Controls.Add(this.txt_CANTIDAD);
            this.Controls.Add(this.txt_INGRESE_PRODUCTO);
            this.Controls.Add(this.txt_PRODUCTO);
            this.Controls.Add(this.btn_BUSCAR);
            this.Controls.Add(this.btn_ELIMINAR);
            this.Controls.Add(this.btn_MODIFICAR);
            this.Controls.Add(this.btn_INSERTAR);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_CUADRO_GRIS)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_INSERTAR;
        private System.Windows.Forms.Button btn_MODIFICAR;
        private System.Windows.Forms.Button btn_ELIMINAR;
        private System.Windows.Forms.Button btn_BUSCAR;
        private System.Windows.Forms.TextBox txt_PRODUCTO;
        private System.Windows.Forms.TextBox txt_INGRESE_PRODUCTO;
        private System.Windows.Forms.TextBox txt_CANTIDAD;
        private System.Windows.Forms.TextBox txt_CODIGO;
        private System.Windows.Forms.Label lbl_CODIGO;
        private System.Windows.Forms.Label lbl_PRODUCTO;
        private System.Windows.Forms.Label lbl_CANTIDAD;
        private System.Windows.Forms.Label lbl_INGRESE_PRODUCTO;
        private System.Windows.Forms.TextBox txt_PRECIO;
        private System.Windows.Forms.Label lbl_PRECIO;
        private System.Windows.Forms.Button btn_PRODUCTOS_ALMACENADOS;
        private System.Windows.Forms.TextBox txt_TOTAL;
        private System.Windows.Forms.Label lbl_PRECIO_TOTAL;
        private System.Windows.Forms.DataGridView dgv_CUADRO_GRIS;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
    }
}

