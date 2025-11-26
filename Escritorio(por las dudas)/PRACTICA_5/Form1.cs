using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRACTICA_5
{
    public partial class Form1 : Form
    {
        // Diccionario de productos y precios
        Dictionary<string, (string producto, double precio)> listaProductos = new Dictionary<string, (string producto, double precio)>()
{
         {"P001", ("Arroz", 3.20)},
         {"P002", ("Fideos", 2.50)},
         {"P003", ("Azúcar", 2.80)},
         {"P004", ("Pan", 0.50)},
         {"P005", ("Leche", 4.00)},
         {"P006", ("Huevo (unidad)", 0.45)},
         {"P007", ("Aceite", 7.50)},
         {"P008", ("Avena", 2.20)},
         {"P009", ("Plátano", 0.40)},
         {"P010", ("Naranja", 0.60)},
         {"P011", ("Manzana", 0.40)},
         {"P012", ("Agua 625ml", 1.20)},
         {"P013", ("Pollo (kg)", 10.50)},
         {"P014", ("Mango", 0.50)},
         {"P015", ("Galletas", 1.50)},
         {"P016", ("Atún", 4.50)},
         {"P017", ("Yogurt", 2.80)},
         {"P018", ("Mantequilla", 3.50)},
         {"P019", ("Sal", 1.00)},
         {"P020", ("Café", 0.20)},
         {"P021", ("Té", 0.30)}
         };

        public Form1()
        {
            InitializeComponent();
        }
        private void txt_CODIGO_TextChanged(object sender, EventArgs e)
        {
            string codigo = txt_CODIGO.Text.Trim().ToUpper();

            if (listaProductos.ContainsKey(codigo))
            {
                txt_PRODUCTO.Text = listaProductos[codigo].producto;
                txt_PRECIO.Text = listaProductos[codigo].precio.ToString("0.00");
            }
            else
            {
                txt_PRODUCTO.Clear();
                txt_PRECIO.Clear();
                txt_TOTAL.Clear();
            }

            CalcularTotal();
        }
        private void txt_CANTIDAD_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            if (double.TryParse(txt_PRECIO.Text, out double precio) &&
                int.TryParse(txt_CANTIDAD.Text, out int cantidad))
            {
                double total = precio * cantidad;
                txt_TOTAL.Text = total.ToString("0.00");
            }
            else
            {
                txt_TOTAL.Text = "";
            }
        }
        private void btn_PRODUCTOS_ALMACENADOS_Click_1(object sender, EventArgs e)
        {
            Form form_1 = new Form2();
            form_1.Show();
        }

        private void btn_INSERTAR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_CODIGO.Text) ||
            string.IsNullOrEmpty(txt_PRODUCTO.Text) ||
            string.IsNullOrEmpty(txt_PRECIO.Text) ||
            string.IsNullOrEmpty(txt_CANTIDAD.Text) ||
            string.IsNullOrEmpty(txt_TOTAL.Text))
            {
                MessageBox.Show("Complete todos los campos antes de insertar.");
                return;
            }

            dgv_CUADRO_GRIS.Rows.Add(
                txt_CODIGO.Text,
                txt_PRODUCTO.Text,
                txt_PRECIO.Text,
                txt_CANTIDAD.Text,
                txt_TOTAL.Text
            );

            txt_CODIGO.Clear();
            txt_PRODUCTO.Clear();
            txt_PRECIO.Clear();
            txt_CANTIDAD.Clear();
            txt_TOTAL.Clear();
            txt_CODIGO.Focus();
        }

        private void btn_MODIFICAR_Click(object sender, EventArgs e)
        {
            if (dgv_CUADRO_GRIS.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para modificar.");
                return;
            }

            // Validar precio
            if (!double.TryParse(txt_PRECIO.Text, out double precio))
            {
                MessageBox.Show("El precio no es válido.");
                return;
            }

            // Validar cantidad
            if (!int.TryParse(txt_CANTIDAD.Text, out int cantidad))
            {
                MessageBox.Show("La cantidad no es válida.");
                return;
            }

            // Calcular total
            double total = precio * cantidad;
            txt_TOTAL.Text = total.ToString("0.00");

            // Reemplazar datos en la fila seleccionada
            dgv_CUADRO_GRIS.CurrentRow.Cells[0].Value = txt_CODIGO.Text;
            dgv_CUADRO_GRIS.CurrentRow.Cells[1].Value = txt_PRODUCTO.Text;
            dgv_CUADRO_GRIS.CurrentRow.Cells[2].Value = txt_PRECIO.Text;
            dgv_CUADRO_GRIS.CurrentRow.Cells[3].Value = txt_CANTIDAD.Text;
            dgv_CUADRO_GRIS.CurrentRow.Cells[4].Value = txt_TOTAL.Text;

            MessageBox.Show("Producto modificado correctamente.");
        }
        private void dgv_CUADRO_GRIS_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

            // Evitar índice inválido o fila nueva vacía
            if (e.RowIndex < 0 || dgv_CUADRO_GRIS.Rows[e.RowIndex].IsNewRow)
                return;

            DataGridViewRow fila = dgv_CUADRO_GRIS.Rows[e.RowIndex];

            // Verificar que la celda NO sea null antes de llamar ToString()
            if (fila.Cells[0].Value == null) return;

            txt_CODIGO.Text = fila.Cells[0].Value?.ToString() ?? "";
            txt_PRODUCTO.Text = fila.Cells[1].Value?.ToString() ?? "";
            txt_PRECIO.Text = fila.Cells[2].Value?.ToString() ?? "";
            txt_CANTIDAD.Text = fila.Cells[3].Value?.ToString() ?? "";
            txt_TOTAL.Text = fila.Cells[4].Value?.ToString() ?? "";
        }

        private void btn_ELIMINAR_Click(object sender, EventArgs e)
        {
            if (dgv_CUADRO_GRIS.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Seguro que deseas eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r == DialogResult.Yes)
            {
                dgv_CUADRO_GRIS.Rows.Remove(dgv_CUADRO_GRIS.CurrentRow);
                MessageBox.Show("Producto eliminado correctamente.");
            }
        }

        private void btn_BUSCAR_Click(object sender, EventArgs e)
        {
            string busqueda = QuitarTildes(txt_INGRESE_PRODUCTO.Text.Trim());

            if (string.IsNullOrEmpty(busqueda))
            {
                MessageBox.Show("Ingrese el nombre del producto a buscar.");
                return;
            }

            bool encontrado = false;
            dgv_CUADRO_GRIS.ClearSelection();

            foreach (DataGridViewRow fila in dgv_CUADRO_GRIS.Rows)
            {
                if (fila.IsNewRow) continue;

                object valorCelda = fila.Cells[1].Value;
                if (valorCelda == null) continue;

                string nombreProducto = QuitarTildes(valorCelda.ToString());

                if (nombreProducto.Contains(busqueda))
                {
                    encontrado = true;
                    fila.Selected = true;
                    dgv_CUADRO_GRIS.CurrentCell = fila.Cells[0];
                    dgv_CUADRO_GRIS.FirstDisplayedScrollingRowIndex = fila.Index;
                }
            }

            if (encontrado)
            {
                MessageBox.Show($"✔ El producto \"{txt_INGRESE_PRODUCTO.Text}\" SÍ está en tu carrito.");
            }
            else
            {
                MessageBox.Show($"✘ El producto \"{txt_INGRESE_PRODUCTO.Text}\" NO se encuentra en tu carrito.");
            }

        }
        public static string QuitarTildes(string texto)
        {
            if (texto == null) return "";

            var normalizado = texto.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();

            foreach (var c in normalizado)
            {
                var categoria = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (categoria != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC).ToLower();
        }
    }
}

