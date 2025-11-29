using System;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MiniCRM_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Opcional: que ya liste los clientes al abrir
            CargarGrid();

            // Poner el cursor en el cuadro de búsqueda
            txtBuscar.Focus();
        }
        private void dgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnEditar.IsEnabled = dgClientes.SelectedItem != null;
        }



        // Cargar grid con filtro opcional (por Nombre / Email)
        private void CargarGrid(string filtro = "")
        {
            try
            {
                using var con = new SQLiteConnection("Data Source=clientes.db;Version=3;");
                con.Open();

                string sql = "SELECT Id, Nombre, Email, Telefono FROM Clientes";

                bool usaFiltro = !string.IsNullOrWhiteSpace(filtro);

                if (usaFiltro)
                {
                    sql += " WHERE Nombre LIKE @f OR Email LIKE @f";
                }

                sql += " ORDER BY Id";

                using var cmd = new SQLiteCommand(sql, con);

                if (usaFiltro)
                {
                    cmd.Parameters.AddWithValue("@f", "%" + filtro + "%");
                }

                using var da = new SQLiteDataAdapter(cmd);

                var dt = new DataTable();
                da.Fill(dt);
                dgClientes.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer SQLite: " + ex.Message);
            }
        }

        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            CargarGrid();
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new AgregarCliente { Owner = this };
            bool? ok = dlg.ShowDialog();
            if (ok == true)
                CargarGrid();   // refresca la tabla si se guardó
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem == null)
            {
                MessageBox.Show("Seleccioná un cliente de la lista.");
                return;
            }
            if (dgClientes.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("No pude leer la fila seleccionada.");
                return;
            }

            int GetInt(object v)
            {
                if (v == null || v == DBNull.Value) return 0;
                return Convert.ToInt32(v);
            }

            string GetStr(object v)
            {
                if (v == null || v == DBNull.Value) return "";
                return v?.ToString() ?? "";
            }

            var cols = row.Row.Table.Columns;
            if (!cols.Contains("Id") || !cols.Contains("Nombre") || !cols.Contains("Email") || !cols.Contains("Telefono"))
            {
                var names = string.Join(", ", cols.Cast<DataColumn>().Select(c => c.ColumnName));
                MessageBox.Show("Columnas encontradas: " + names + "\nEspero: Id, Nombre, Email, Telefono");
                return;
            }

            int id = GetInt(row.Row["Id"]);
            string nombre = GetStr(row.Row["Nombre"]);
            string email = GetStr(row.Row["Email"]);
            string telefono = GetStr(row.Row["Telefono"]);

            var win = new EditarCliente(id, nombre, email, telefono) { Owner = this };

            bool ok = (win.ShowDialog() == true);
            if (ok) CargarGrid();
        }

        // 🔍 Botón Buscar
        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            CargarGrid(filtro);
        }

        // 🧹 Botón Limpiar
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtBuscar.Text = string.Empty;
            CargarGrid();
        }
    }
}
