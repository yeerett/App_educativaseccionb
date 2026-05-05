
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace educativaapp
{
	public partial class MainForm : Form
	{
		public MainForm()
		{	
			InitializeComponent();
			cargarusuario();
			
		}
	}
	
	public void CargarUsuarios(){
		
			try {
				
				using (MySqlConnection conexion = new MySqlConnection(cadenaConexion)) 
				{
					
					string consulta = "SELECT  id, nombre, clave, rol from usuario";
					
					conexion.Open();
					
					MySqlDataAdapter adaptador = new MySqlDataAdapter(consulta, conexion);
					DataTable tabla = new DataTable(); 
					adaptador.Fill(tabla);
				
					dgvUsuarios.DataSource = tabla;
					lblEstado.Text = string.Format("Cargados {0} usuarios.", tabla.Rows.Count);
					
				}
	}
}
