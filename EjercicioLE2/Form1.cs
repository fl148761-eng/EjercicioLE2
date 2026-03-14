using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioLE2
{
    public partial class Form1 : Form

    {
        //lista enlazada para almacenar objetos de tipo Imagen
        LinkedList<Imagen> listaImagenes = new LinkedList<Imagen>();
        public Form1()
        {
            InitializeComponent();
        }
        //Metodo para mostrar los datos de la lista en el DataGridView
        void MostrarDatos()
        {
            dgvRegistro.Rows.Clear(); //Limpia todas las filas del DataGridView
            //Recorre cada imagen almacenada en la lista
            foreach (Imagen img in listaImagenes)
            {
                //Agrega los datos de la imagen al DataGridView
                dgvRegistro.Rows.Add(img.Nombre, img.Formato, img.Tamano, img.Resolucion);
            }
        }
        
        //Evento del Form1 
        private void Form1_Load(object sender, EventArgs e)
        {
            //Ayuda a agregar los formatos de imagen al ComboBox
            cmbFormato.Items.Add("JPG");
            cmbFormato.Items.Add("PNG");
            cmbFormato.Items.Add("JPEG");
            cmbFormato.Items.Add("BMP");
            cmbFormato.Items.Add("GIF");

            //Columnas del dataGridView
            dgvRegistro.Columns.Add("Nombre", "Nombre");
            dgvRegistro.Columns.Add("Formato", "Formato");
            dgvRegistro.Columns.Add("Tamano", "Tamaño");
            dgvRegistro.Columns.Add("Resolucion", "Resolución");
        }
        //Evento Click del boto que inserta los datos al incio
        private void btnInsertarI_Click(object sender, EventArgs e)
        {
            //Nuevo objeto Imagen con los datos ingresados
            Imagen img = new Imagen(txtNombre.Text, cmbFormato.Text, txtTamano.Text, txtResolucion.Text);

            listaImagenes.AddFirst(img); //Iserta los datos al inicio de la Fila 
            MostrarDatos(); //Muestra los Datos en la lista 
        }
        //Evento Click del boto que inserta los datos al final 
        private void btnInsertarF_Click(object sender, EventArgs e)
        {
            //Nuevo objeto Imagen con los datos ingresados
            Imagen img = new Imagen(txtNombre.Text, cmbFormato.Text, txtTamano.Text, txtResolucion.Text);

            listaImagenes.AddLast(img); //Inserta los datos al final de la Fila 
            MostrarDatos(); //Actualiza la lista 
        }
        //Evento Click del boto que inserta los datos en medio de la lista
        private void btnInsertarM_Click(object sender, EventArgs e)
        {
            //Indica q si la lista esta vacia no genera esta acción 
            if (listaImagenes.Count == 0) 
                return;
            //Nueva imagen con los datos ingresados
            Imagen img = new Imagen(txtNombre.Text, cmbFormato.Text, txtTamano.Text, txtResolucion.Text);

            var nodo = listaImagenes.First; //Se obtiene el primer nodo de la lista

            listaImagenes.AddAfter(nodo, img);  //Inserta la imagen después del primer nodo
            MostrarDatos(); //Actualiza la lista 
        }
        //Evento click del boton buscar 
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            //Recorre cada imagen de la lista
            foreach (Imagen img in listaImagenes)
            {
                //Verifica si el nombre coincide con el ingresado
                if (img.Nombre == txtNombre.Text)
                {
                    //Si es encontrado mostrara un mensaje con la información
                    MessageBox.Show(
                        "Imagen encontrada\n\n" +
                        "Nombre: " + img.Nombre + "\n" +
                        "Formato: " + img.Formato + "\n" +
                        "Tamaño: " + img.Tamano + "\n" +
                        "Resolución: " + img.Resolucion
                    );
                    return;
                }
            }
            //Mensaje si no se encuentra la imagen
            MessageBox.Show("Imagen no encontrada :(");
        }
        //Evento Click del boton de eliminar 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Verifica si hay una fila seleccionada
            if (dgvRegistro.SelectedRows.Count == 0)
            {
                //Si no hay una fila seleccionada mandara este mensaje 
                MessageBox.Show("Seleccione un registro para eliminar");
                return;
            }
            //Obtiene el índice de la fila seleccionada
            int index = dgvRegistro.SelectedRows[0].Index;
            //Obtiene el primer nodo de la lista
            LinkedListNode<Imagen> nodo = listaImagenes.First;
            //Recorre la lista hasta llegar al nodo seleccionado
            for (int i = 0; i < index; i++)
            {
                nodo = nodo.Next;
            }

            listaImagenes.Remove(nodo); //Elimina el nodo de la lista

            MostrarDatos(); //Actualiza la lista 

            MessageBox.Show("Registro eliminado"); //Manada mensaje que indica q el registro fue eliminado 
        }
    }
}
