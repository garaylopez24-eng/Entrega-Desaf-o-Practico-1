namespace WinFormsApp1
{
    partial class btnEditarUsuario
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
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            txtGenero = new TextBox();
            lblTitulo = new Label();
            lblAutor = new Label();
            lblGenero = new Label();
            btnAgregar = new Button();
            dgvLibros = new DataGridView();
            btnEliminar = new Button();
            btnEditar = new Button();
            label1 = new Label();
            txtNombreUsuario = new TextBox();
            label2 = new Label();
            txtIDUsuario = new TextBox();
            btnAgregarUsuario = new Button();
            dgvUsuarios = new DataGridView();
            btnEliminarUsuario = new Button();
            btnCrearUsuario = new Button();
            cmbRolUsuario = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(113, 6);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 0;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(113, 35);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(100, 23);
            txtAutor.TabIndex = 1;
            // 
            // txtGenero
            // 
            txtGenero.Location = new Point(113, 64);
            txtGenero.Name = "txtGenero";
            txtGenero.Size = new Size(100, 23);
            txtGenero.TabIndex = 2;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(40, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(37, 15);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Título";
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(40, 35);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(37, 15);
            lblAutor.TabIndex = 4;
            lblAutor.Text = "Autor";
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.Location = new Point(40, 64);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(45, 15);
            lblGenero.TabIndex = 5;
            lblGenero.Text = "Género";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(12, 93);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar Libro";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // dgvLibros
            // 
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(-2, 122);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.Size = new Size(272, 150);
            dgvLibros.TabIndex = 7;
            dgvLibros.CellContentClick += dgvLibros_CellContentClick;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(83, 93);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar Libro";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(164, 93);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(75, 23);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar Libro";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(447, 17);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 10;
            label1.Text = "Nombre";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(539, 14);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(99, 23);
            txtNombreUsuario.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(480, 46);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 12;
            label2.Text = "ID";
            // 
            // txtIDUsuario
            // 
            txtIDUsuario.Location = new Point(538, 43);
            txtIDUsuario.Name = "txtIDUsuario";
            txtIDUsuario.Size = new Size(100, 23);
            txtIDUsuario.TabIndex = 13;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Location = new Point(447, 98);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(75, 23);
            btnAgregarUsuario.TabIndex = 14;
            btnAgregarUsuario.Text = "Agregar Usuario";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            btnAgregarUsuario.Click += btnAgregarUsuario_Click;
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(447, 127);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.Size = new Size(254, 150);
            dgvUsuarios.TabIndex = 15;
            dgvUsuarios.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnEliminarUsuario
            // 
            btnEliminarUsuario.Location = new Point(545, 101);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(75, 23);
            btnEliminarUsuario.TabIndex = 16;
            btnEliminarUsuario.Text = "Eliminar Usuario";
            btnEliminarUsuario.UseVisualStyleBackColor = true;
            btnEliminarUsuario.Click += btnEliminarUsuario_Click;
            // 
            // btnCrearUsuario
            // 
            btnCrearUsuario.Location = new Point(626, 101);
            btnCrearUsuario.Name = "btnCrearUsuario";
            btnCrearUsuario.Size = new Size(75, 23);
            btnCrearUsuario.TabIndex = 17;
            btnCrearUsuario.Text = "Editar Usuario";
            btnCrearUsuario.UseVisualStyleBackColor = true;
            btnCrearUsuario.Click += btnCrearUsuario_Click;
            // 
            // cmbRolUsuario
            // 
            cmbRolUsuario.FormattingEnabled = true;
            cmbRolUsuario.Items.AddRange(new object[] { "Administrador", "Lector", "", "" });
            cmbRolUsuario.Location = new Point(519, 72);
            cmbRolUsuario.Name = "cmbRolUsuario";
            cmbRolUsuario.Size = new Size(121, 23);
            cmbRolUsuario.TabIndex = 18;
            // 
            // btnEditarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 457);
            Controls.Add(cmbRolUsuario);
            Controls.Add(btnCrearUsuario);
            Controls.Add(btnEliminarUsuario);
            Controls.Add(dgvUsuarios);
            Controls.Add(btnAgregarUsuario);
            Controls.Add(txtIDUsuario);
            Controls.Add(label2);
            Controls.Add(txtNombreUsuario);
            Controls.Add(label1);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvLibros);
            Controls.Add(btnAgregar);
            Controls.Add(lblGenero);
            Controls.Add(lblAutor);
            Controls.Add(lblTitulo);
            Controls.Add(txtGenero);
            Controls.Add(txtAutor);
            Controls.Add(txtTitulo);
            Name = "btnEditarUsuario";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitulo;
        private TextBox txtAutor;
        private TextBox txtGenero;
        private Label lblTitulo;
        private Label lblAutor;
        private Label lblGenero;
        private Button btnAgregar;
        private DataGridView dgvLibros;
        private Button btnEliminar;
        private Button btnEditar;
        private Label label1;
        private TextBox txtNombreUsuario;
        private Label label2;
        private TextBox txtIDUsuario;
        private Button btnAgregarUsuario;
        private DataGridView dgvUsuarios;
        private Button btnEliminarUsuario;
        private Button btnCrearUsuario;
        private ComboBox cmbRolUsuario;
    }
}
