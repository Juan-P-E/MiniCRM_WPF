using System;
using System.Data.SQLite;
using System.Text.RegularExpressions;
using System.Windows;

namespace MiniCRM_WPF
{
    public partial class AgregarCliente : Window
    {
        public AgregarCliente()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = (txtNombre.Text ?? "").Trim();
            string email = (txtEmail.Text ?? "").Trim().ToLower();
            string tel = (txtTelefono.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Nombre y Email son obligatorios.");
                return;
            }

            var rx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!rx.IsMatch(email))
            {
                MessageBox.Show("Email inválido.");
                return;
            }

            try
            {
                using var con = new SQLiteConnection("Data Source=clientes.db;Version=3;");
                con.Open();

                const string sql = "INSERT OR IGNORE INTO Clientes (Nombre, Email, Telefono) VALUES (@n, @e, @t)";
                using var cmd = new SQLiteCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@t", tel);

                int filas = cmd.ExecuteNonQuery();
                if (filas == 0)
                {
                    MessageBox.Show("Ya existe un cliente con ese email. No se insertó.");
                    return;
                }

                this.DialogResult = true; // OK
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en SQLite: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
