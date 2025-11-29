using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
namespace MiniCRM_WPF
{
    public partial class EditarCliente : Window
    {
        int _id;

        public EditarCliente(int id, string nombre, string email, string telefono)
        {
            InitializeComponent();

            _id = id;
            txtNombre.Text = nombre;
            txtEmail.Text = email;
            txtTelefono.Text = telefono;
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre es obligatorio.");
                txtNombre.Focus();
                return;
            }

            try
            {
                using var con = new SQLiteConnection("Data Source=clientes.db;Version=3;");
                con.Open();

                using var cmd = new SQLiteCommand(
                    "UPDATE Clientes SET Nombre=@n, Email=@e, Telefono=@t WHERE Id=@id", con);

                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@t",
                    string.IsNullOrWhiteSpace(telefono) ? (object)DBNull.Value : telefono);
                cmd.Parameters.AddWithValue("@id", _id);

                cmd.ExecuteNonQuery();

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar en SQLite: " + ex.Message);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

}
    
