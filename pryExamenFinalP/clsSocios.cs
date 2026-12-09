using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace pryExamenFinalP
{
    internal class clsSocios
    {

        private OleDbConnection conexion = new OleDbConnection();
        private OleDbCommand comando = new OleDbCommand();
        private OleDbDataAdapter adaptador = new OleDbDataAdapter();

        private String Tabla = "Socio";

        private string CadenaConexion =
            "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=BD_Clientes.mdb";

        private int dni;
        private string nombre;
        private string domicilio;
        private int idBarrio;
        private int idActividad;
        private decimal deuda;

        public Int32 DNI
        {
            get { return dni; }
            set { dni = value; }
        }

        public String Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public String Domicilio
        {
            get { return domicilio; }
            set { domicilio = value; }
        }

        public Int32 IdBarrio
        {
            get { return idBarrio; }
            set { idBarrio = value; }
        }

        public Int32 IdActividad
        {
            get { return idActividad; }
            set { idActividad = value; }
        }

        public Decimal Deuda
        {
            get { return deuda; }
            set { deuda = value; }
        }

        public void Guardar()
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                DataTable tabla = DS.Tables[Tabla];
                DataRow fila = tabla.NewRow();

                fila["IdSocio"] = dni;
                fila["Nombre"] = nombre;
                fila["Direccion"] = domicilio;
                fila["idBarrio"] = idBarrio;
                fila["idActividad"] = idActividad;
                fila["Deuda"] = deuda;

                tabla.Rows.Add(fila);

                OleDbCommandBuilder conciliaCambios = new OleDbCommandBuilder(adaptador);

                adaptador.Update(DS, Tabla);

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        public void CargarBarrios(ComboBox combo)
        {
            conexion.ConnectionString = CadenaConexion;
            conexion.Open();

            comando.Connection = conexion;
            comando.CommandType = CommandType.TableDirect;
            comando.CommandText = "Barrio";

            adaptador = new OleDbDataAdapter(comando);
            DataSet DS = new DataSet();
            adaptador.Fill(DS, "Barrio");

            combo.DataSource = DS.Tables["Barrio"];
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "idBarrio";

            conexion.Close();
        }

        public void CargarActividades(ComboBox combo)
        {
            conexion.ConnectionString = CadenaConexion;
            conexion.Open();

            comando.Connection = conexion;
            comando.CommandType = CommandType.TableDirect;
            comando.CommandText = "Actividad";

            adaptador = new OleDbDataAdapter(comando);
            DataSet DS = new DataSet();
            adaptador.Fill(DS, "Actividad");

            combo.DataSource = DS.Tables["Actividad"];
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "idActividad";

            conexion.Close();
        }


        public string Buscar(Int32 pDNI)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                String Resultado = "";

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        if (DR.GetInt32(0) == pDNI)
                        {
                            Resultado = DR.GetString(1);

                            dni = DR.GetInt32(0);
                            nombre = DR.GetString(1);
                            domicilio = DR.GetString(2);
                            idBarrio = DR.GetInt32(3);
                            idActividad = DR.GetInt32(4);
                            deuda = DR.GetDecimal(5);
                        }
                    }
                }

                conexion.Close();

                return Resultado;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return "";
            }
        }



        public void Modificar(Int32 pDNI)
        {
            try
            {
                string Sql = "UPDATE Socio SET Nombre = '" + nombre +
                    "', Direccion = '" + domicilio +
                    "', idBarrio = " + idBarrio.ToString() +
                    ", idActividad = " + idActividad.ToString() +
                    ", Deuda = " + deuda.ToString() +
                    " WHERE IdSocio = " + pDNI.ToString();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = Sql;

                comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }


        public void Eliminar(Int32 pDNI)
        {
            try
            {
                string Sql = " DELETE * FROM Socio WHERE IdSocio = " + pDNI.ToString();

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = Sql;

                comando.ExecuteNonQuery();

                conexion.Close();

                MessageBox.Show("Socio eliminado correctamente");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }


        public void ListarSocios(ComboBox Combo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);

                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                Combo.DataSource = DS.Tables[Tabla];
                Combo.DisplayMember = "Nombre";
                Combo.ValueMember = "IdSocio";
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
            finally
            {
                conexion.Close();
            }
        }

        public string BuscarBarrio(Int32 IdBarrio)
        {
            string Resultado = "";

            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Barrio";

                OleDbDataReader DR = comando.ExecuteReader();

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        if (DR.GetInt32(0) == IdBarrio)
                        {
                            Resultado = DR.GetString(1);
                        }
                    }
                }

                conexion.Close();
                return Resultado;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return "";
            }
        }


        public string BuscarActividad(Int32 IdActividad)
        {
            string Resultado = "";

            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Actividad";

                OleDbDataReader DR = comando.ExecuteReader();

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        if (DR.GetInt32(0) == IdActividad)
                        {
                            Resultado = DR.GetString(1);
                        }
                    }
                }

                conexion.Close();
                return Resultado;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return "";
            }
        }











    }
}
