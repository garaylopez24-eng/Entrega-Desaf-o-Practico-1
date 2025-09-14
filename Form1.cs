using System.Collections.Generic;


namespace WinFormsApp1
{
    public partial class btnEditarUsuario : Form
    {
        List<Libro> listaLibros = new List<Libro>();


        public btnEditarUsuario()
        {
            InitializeComponent();
            dgvUsuarios.AutoGenerateColumns = true;
            dgvLibros.AutoGenerateColumns = true;


        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            string titulo = txtTitulo.Text;
            string autor = txtAutor.Text;
            string genero = txtGenero.Text;

            // Crear el objeto Libro
            Libro nuevoLibro = new Libro(titulo, autor, genero);

            // Agregarlo a la lista
            listaLibros.Add(nuevoLibro);

            // Mostrar la lista en el DataGridView
            dgvLibros.DataSource = null; // Reinicia la tabla
            dgvLibros.DataSource = listaLibros;

            // Limpiar los campos
            txtTitulo.Clear();
            txtAutor.Clear();
            txtGenero.Clear();



        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {


            {
                if (dgvLibros.SelectedRows.Count > 0)
                {
                    int index = dgvLibros.SelectedRows[0].Index;

                    if (index >= 0 && index < listaLibros.Count)
                    {
                        DialogResult result = MessageBox.Show("¿Estás seguro de que quieres eliminar este libro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            listaLibros.RemoveAt(index);

                            dgvLibros.DataSource = null;
                            dgvLibros.DataSource = listaLibros;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un libro en la tabla para eliminarlo.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


        }

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTitulo.Text = listaLibros[e.RowIndex].Titulo;
                txtAutor.Text = listaLibros[e.RowIndex].Autor;
                txtGenero.Text = listaLibros[e.RowIndex].Genero;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)

        {
            if (dgvLibros.SelectedRows.Count > 0)
            {
                int index = dgvLibros.SelectedRows[0].Index;

                if (index >= 0 && index < listaLibros.Count)
                {
                    // Validar campos
                    if (string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                        string.IsNullOrWhiteSpace(txtAutor.Text) ||
                        string.IsNullOrWhiteSpace(txtGenero.Text))
                    {
                        MessageBox.Show("Completa todos los campos antes de editar.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Actualizar datos del libro
                    listaLibros[index].Titulo = txtTitulo.Text.Trim();
                    listaLibros[index].Autor = txtAutor.Text.Trim();
                    listaLibros[index].Genero = txtGenero.Text.Trim();

                    // Refrescar tabla
                    dgvLibros.DataSource = null;
                    dgvLibros.DataSource = listaLibros;

                    // Limpiar campos
                    txtTitulo.Clear();
                    txtAutor.Clear();
                    txtGenero.Clear();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un libro para editar.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        List<Usuario> listaUsuarios = new List<Usuario>();



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            // 1. Tomar los datos de los campos
            string nombre = txtNombreUsuario.Text.Trim();
            string id = txtIDUsuario.Text.Trim();
            string? rol = cmbRolUsuario.SelectedItem?.ToString(); // ← Aquí tomamos el rol del ComboBox

            // 2. Validar que todos los campos estén llenos
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(rol))
            {
                MessageBox.Show("Completa todos los campos, incluyendo el rol.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Crear el nuevo usuario
            Usuario nuevoUsuario = new Usuario(nombre, id, rol);

            // 4. Agregarlo a la lista
            listaUsuarios.Add(nuevoUsuario);

            // 5. Refrescar la tabla
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios;

            // 6. Limpiar los campos
            txtNombreUsuario.Clear();
            txtIDUsuario.Clear();
            cmbRolUsuario.SelectedIndex = -1;

            // 7. Mostrar mensaje de éxito
            MessageBox.Show("Usuario creado correctamente con rol.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }






        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {


            {
                if (dgvUsuarios.SelectedRows.Count > 0)
                {
                    int index = dgvUsuarios.SelectedRows[0].Index;

                    if (index >= 0 && index < listaUsuarios.Count)
                    {
                        DialogResult result = MessageBox.Show("¿Eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            listaUsuarios.RemoveAt(index);

                            dgvUsuarios.DataSource = null;
                            dgvUsuarios.DataSource = listaUsuarios;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Selecciona un usuario en la tabla.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


        }


        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                int index = dgvUsuarios.SelectedRows[0].Index;

                if (index >= 0 && index < listaUsuarios.Count)
                {
                    if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) || string.IsNullOrWhiteSpace(txtIDUsuario.Text))
                    {
                        MessageBox.Show("Completa todos los campos.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    listaUsuarios[index].Nombre = txtNombreUsuario.Text.Trim();
                    listaUsuarios[index].ID = txtIDUsuario.Text.Trim();

                    dgvUsuarios.DataSource = null;
                    dgvUsuarios.DataSource = listaUsuarios;

                    txtNombreUsuario.Clear();
                    txtIDUsuario.Clear();
                }
            }
            else
            {
                MessageBox.Show("Selecciona un usuario para editar.", "Sin selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreUsuario.Text.Trim();
            string id = txtIDUsuario.Text.Trim();
            string rol = cmbRolUsuario.SelectedItem?.ToString() ?? "";



            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(id) || string.IsNullOrEmpty(rol))
            {
                MessageBox.Show("Completa todos los campos, incluyendo el rol.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario nuevoUsuario = new Usuario(nombre, id, rol); // ← Ahora sí puedes usar 'rol'
            listaUsuarios.Add(nuevoUsuario);

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = listaUsuarios;

            txtNombreUsuario.Clear();
            txtIDUsuario.Clear();
            cmbRolUsuario.SelectedIndex = -1;

            MessageBox.Show("Usuario creado correctamente con rol.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }


}






