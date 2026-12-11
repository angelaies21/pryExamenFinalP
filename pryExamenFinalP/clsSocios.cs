using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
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


        private Int32 cantidad;
        private Decimal mayorDeuda;
        private Decimal menorDeuda;
        private Decimal promedioDeuda;
        private Decimal totalDeuda;

        public Decimal MayorDeuda
        {
            get { return mayorDeuda; }
        }

        public Decimal MenorDeuda
        {
            get { return menorDeuda; }
        }

        public Decimal PromedioDeuda
        {
            get { return promedioDeuda; }
        }

        public Decimal TotalDeuda
        {
            get { return totalDeuda; }
        }



        public Int32 Cantidad
        {
            get { return cantidad; }
        }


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


        public void Listar(DataGridView Grilla)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                Grilla.Rows.Clear();

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        Grilla.Rows.Add(
                            DR.GetInt32(0),
                            DR.GetString(1),
                            DR.GetString(2),
                            DR.GetInt32(3),
                            DR.GetInt32(4),
                            DR.GetDecimal(5)
                        );
                    }
                }

                DR.Close();
                conexion.Close();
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


        public void BuscarNombre(String Nombre)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        if (DR.GetString(1) == Nombre)
                        {
                            dni = DR.GetInt32(0);
                            nombre = DR.GetString(1);
                            domicilio = DR.GetString(2);
                            idBarrio = DR.GetInt32(3);
                            idActividad = DR.GetInt32(4);
                            deuda = DR.GetDecimal(5);
                        }
                    }
                }

                DR.Close();
                conexion.Close();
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



        public void CargarNombres(ComboBox Combo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                Combo.Items.Clear();

                while (DR.Read())
                {
                    Combo.Items.Add(DR.GetString(1));
                }

                DR.Close();
                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }



        public void ListarSocios(DataGridView Grilla)
        {
            try
            { 
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();
                Grilla.Rows.Clear();

                cantidad = 0;
                totalDeuda = 0;
                mayorDeuda = 0;
                menorDeuda = 0;

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        Decimal deudaSocio = DR.GetDecimal(5);

                        Grilla.Rows.Add(
                            DR.GetInt32(0),
                            DR.GetString(1),
                            deudaSocio
                        );

                        if (cantidad == 0)
                        {
                            mayorDeuda = deudaSocio;
                            menorDeuda = deudaSocio;
                        }
                        else
                        {
                            if (deudaSocio > mayorDeuda)
                                mayorDeuda = deudaSocio;

                            if (deudaSocio < menorDeuda)
                                menorDeuda = deudaSocio;
                        }

                        totalDeuda = totalDeuda + deudaSocio;
                        cantidad++;
                    }
                }

                if (cantidad > 0)
                    promedioDeuda = totalDeuda / cantidad;
                else
                    promedioDeuda = 0;

                DR.Close();
                conexion.Close();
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


        public void ExportarSocios(String NombreArchivo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();
                StreamWriter AD = new StreamWriter(NombreArchivo, false, Encoding.UTF8);

                AD.WriteLine("Listado de Socios");
                AD.WriteLine("DNI;Nombre;Deuda");

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        AD.Write(DR.GetInt32(0));
                        AD.Write(";");
                        AD.Write(DR.GetString(1));
                        AD.Write(";");
                        AD.WriteLine(DR.GetDecimal(5));
                    }
                }

                DR.Close();
                AD.Close();
                conexion.Close();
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


        public void ReporteSociosCuadroDialogo(string NombreArchivo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                StreamWriter AD = new StreamWriter(NombreArchivo, false, Encoding.UTF8);

                AD.WriteLine("Listado de Socios\n");
                AD.WriteLine("DNI;Nombre;Deuda");

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        AD.Write(DR.GetInt32(0));
                        AD.Write(";");
                        AD.Write(DR.GetString(1));
                        AD.Write(";");
                        AD.WriteLine(DR.GetDecimal(5));
                    }
                }

                DR.Close();
                AD.Close();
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


        public void Imprimir(PrintPageEventArgs reporte)
        {
            try
            {
                Font LetraTitulo1 = new Font("Arial", 20);
                Font LetraTitulo2 = new Font("Arial", 12);
                Font LetraTexto = new Font("Arial", 8);

                Int32 f = 200;

                reporte.Graphics.DrawString("Listado de Socios",
                    LetraTitulo1, Brushes.Red, 100, 100);

                reporte.Graphics.DrawString("DNI",
                    LetraTitulo2, Brushes.Blue, 100, 180);

                reporte.Graphics.DrawString("Nombre",
                    LetraTitulo2, Brushes.Blue, 250, 180);

                reporte.Graphics.DrawString("Deuda",
                    LetraTitulo2, Brushes.Blue, 450, 180);

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);

                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        reporte.Graphics.DrawString(
                            fila[0].ToString(),
                            LetraTexto, Brushes.Black, 100, f);

                        reporte.Graphics.DrawString(
                            fila[1].ToString(),
                            LetraTexto, Brushes.Black, 250, f);

                        reporte.Graphics.DrawString(
                            fila[2].ToString(),
                            LetraTexto, Brushes.Black, 450, f);

                        f = f + 15;
                    }
                }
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




        public void ListarDeudores(DataGridView Grilla)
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

                Grilla.Rows.Clear();

                cantidad = 0;
                totalDeuda = 0;
                mayorDeuda = 0;
                menorDeuda = 0;
                promedioDeuda = 0;

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow x in DS.Tables[Tabla].Rows)
                    {
                        Decimal deudaSocio = Convert.ToDecimal(x[5]);

                        if (deudaSocio > 0)
                        {
                            Grilla.Rows.Add(
                                x[0],
                                x[1],
                                deudaSocio
                            );

                            if (cantidad == 0)
                            {
                                mayorDeuda = deudaSocio;
                                menorDeuda = deudaSocio;
                            }

                            if (deudaSocio > mayorDeuda)
                                mayorDeuda = deudaSocio;

                            if (deudaSocio < menorDeuda)
                                menorDeuda = deudaSocio;

                            totalDeuda = totalDeuda + deudaSocio;
                            cantidad++;
                        }
                    }
                }

                if (cantidad > 0)
                    promedioDeuda = totalDeuda / cantidad;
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


        public void ReporteDeudores(string NombreArchivo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                StreamWriter AD = new StreamWriter(NombreArchivo, false, Encoding.UTF8);

                AD.WriteLine("Listado de Socios Deudores\n");
                AD.WriteLine("DNI;Nombre;Deuda");

                cantidad = 0;
                totalDeuda = 0;

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        Decimal deudaSocio = DR.GetDecimal(5);

                        if (deudaSocio > 0)
                        {
                            AD.Write(DR.GetInt32(0));
                            AD.Write(";");
                            AD.Write(DR.GetString(1));
                            AD.Write(";");
                            AD.WriteLine(deudaSocio);

                            cantidad++;
                            totalDeuda = totalDeuda + deudaSocio;
                        }
                    }

                    AD.Write("\nCantidad de deudores:;;");
                    AD.WriteLine(cantidad);
                    AD.Write("Deuda total:;;");
                    AD.WriteLine(totalDeuda);
                }

                DR.Close();
                AD.Close();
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



        public void ImprimirDeudores(PrintPageEventArgs reporte)
        {
            try
            {
                Font LetraTitulo1 = new Font("Arial", 20);
                Font LetraTitulo2 = new Font("Arial", 12);
                Font LetraTexto = new Font("Arial", 8);

                Int32 f = 200;

                reporte.Graphics.DrawString("Listado de Deudores",
                    LetraTitulo1, Brushes.Red, 100, 100);

                reporte.Graphics.DrawString("DNI",
                    LetraTitulo2, Brushes.Blue, 100, 180);

                reporte.Graphics.DrawString("Nombre",
                    LetraTitulo2, Brushes.Blue, 300, 180);

                reporte.Graphics.DrawString("Deuda",
                    LetraTitulo2, Brushes.Blue, 500, 180);

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);

                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToDecimal(fila[5]) > 0)
                        {
                            reporte.Graphics.DrawString(
                                fila[0].ToString(),
                                LetraTexto, Brushes.Black, 100, f);

                            reporte.Graphics.DrawString(
                                fila[1].ToString(),
                                LetraTexto, Brushes.Black, 300, f);

                            reporte.Graphics.DrawString(
                                fila[5].ToString(),
                                LetraTexto, Brushes.Black, 500, f);

                            f = f + 15;
                        }
                    }
                }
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






        public void ListarActividad(DataGridView Grilla, String NombreActividad)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Actividad";

                OleDbDataReader DR = comando.ExecuteReader();

                Int32 IdActividad = 0;

                while (DR.Read())
                {
                    if (DR.GetString(1) == NombreActividad)
                    {
                        IdActividad = DR.GetInt32(0);
                    }
                }

                DR.Close();
                conexion.Close();

                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                Grilla.Rows.Clear();

                DR = comando.ExecuteReader();

                cantidad = 0;
                totalDeuda = 0;
                mayorDeuda = 0;
                menorDeuda = 0;
                promedioDeuda = 0;

                while (DR.Read())
                {
                    if (DR.GetInt32(4) == IdActividad)
                    {
                        Decimal deudaSocio = DR.GetDecimal(5);

                        Grilla.Rows.Add(
                            DR.GetInt32(0),
                            DR.GetString(1),
                            deudaSocio
                        );

                        if (cantidad == 0)
                        {
                            mayorDeuda = deudaSocio;
                            menorDeuda = deudaSocio;
                        }

                        if (deudaSocio > mayorDeuda)
                            mayorDeuda = deudaSocio;

                        if (deudaSocio < menorDeuda)
                            menorDeuda = deudaSocio;

                        totalDeuda = totalDeuda + deudaSocio;
                        cantidad++;
                    }
                }

                if (cantidad > 0)
                    promedioDeuda = totalDeuda / cantidad;

                DR.Close();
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





        public void CargarAct(ComboBox Combo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Actividad";

                OleDbDataReader DR = comando.ExecuteReader();

                Combo.Items.Clear();

                if (DR.HasRows)
                {
                    while (DR.Read())
                    {
                        Combo.Items.Add(DR.GetString(1));
                    }
                }

                DR.Close();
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


        public void ReporteActividad(String NombreArchivo, String NombreActividad)
        {
            try
            {
                Int32 IdActividad = 0;

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Actividad";

                OleDbDataReader DR = comando.ExecuteReader();

                while (DR.Read())
                {
                    if (DR.GetString(1) == NombreActividad)
                    {
                        IdActividad = DR.GetInt32(0);
                    }
                }

                DR.Close();
                conexion.Close();

                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                DR = comando.ExecuteReader();

                StreamWriter AD = new StreamWriter(NombreArchivo);

                AD.WriteLine("DNI;Nombre;Deuda");

                while (DR.Read())
                {
                    if (DR.GetInt32(4) == IdActividad)
                    {
                        AD.Write(DR.GetInt32(0));
                        AD.Write(";");
                        AD.Write(DR.GetString(1));
                        AD.Write(";");
                        AD.WriteLine(DR.GetDecimal(5));
                    }
                }

                DR.Close();
                AD.Close();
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




        public void ImprimirActividad(PrintPageEventArgs reporte, String NombreActividad)
        {
            try
            {
                Font LetraTitulo1 = new Font("Arial", 20);
                Font LetraTitulo2 = new Font("Arial", 12);
                Font LetraTexto = new Font("Arial", 8);

                Int32 IdActividad = 0;
                Int32 f = 200;

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Actividad";

                OleDbDataReader DR = comando.ExecuteReader();

                while (DR.Read())
                {
                    if (DR.GetString(1) == NombreActividad)
                        IdActividad = DR.GetInt32(0);
                }

                DR.Close();
                conexion.Close();

                reporte.Graphics.DrawString("Listado de Socios por Actividad",
                    LetraTitulo1, Brushes.Red, 100, 100);

                reporte.Graphics.DrawString("DNI",
                    LetraTitulo2, Brushes.Blue, 100, 180);

                reporte.Graphics.DrawString("Nombre del socio",
                    LetraTitulo2, Brushes.Blue, 250, 180);

                reporte.Graphics.DrawString("Deuda",
                    LetraTitulo2, Brushes.Blue, 450, 180);

                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataAdapter adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();

                adaptador.Fill(DS, Tabla);

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToInt32(fila[4]) == IdActividad)
                        {
                            reporte.Graphics.DrawString(
                                fila[0].ToString(),
                                LetraTexto, Brushes.Black, 100, f);

                            reporte.Graphics.DrawString(
                                fila[1].ToString(),
                                LetraTexto, Brushes.Black, 250, f);

                            reporte.Graphics.DrawString(
                                fila[5].ToString(),
                                LetraTexto, Brushes.Black, 450, f);

                            f = f + 15;
                        }
                    }
                }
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





        public void CargarBarrio(ComboBox Combo)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Barrio";

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();

                adaptador.Fill(DS, "Barrio");
                Combo.DataSource = DS.Tables["Barrio"];
                Combo.DisplayMember = "Nombre";
                Combo.ValueMember = "idBarrio";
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



        public void ListarBarrio(DataGridView Grilla, Int32 IdBarrio)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();
                Grilla.Rows.Clear();

                cantidad = 0;
                totalDeuda = 0;
                mayorDeuda = 0;
                menorDeuda = 0;
                promedioDeuda = 0;

                while (DR.Read())
                {
                    if (DR.GetInt32(3) == IdBarrio)
                    {
                        Decimal deudaSocio = DR.GetDecimal(5);
                        Grilla.Rows.Add(DR.GetInt32(0), DR.GetString(1), deudaSocio);
                        if (cantidad == 0)
                        {
                            mayorDeuda = deudaSocio;
                            menorDeuda = deudaSocio;
                        }
                        if (deudaSocio > mayorDeuda)
                            mayorDeuda = deudaSocio;
                        if (deudaSocio < menorDeuda)
                            menorDeuda = deudaSocio;
                        totalDeuda = totalDeuda + deudaSocio;
                        cantidad++;
                    }
                }
                if (cantidad > 0)
                    promedioDeuda = totalDeuda / cantidad;
                DR.Close();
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



        public void ReporteBarrio(string NombreArchivo, Int32 IdBarrio)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                OleDbDataReader DR = comando.ExecuteReader();

                StreamWriter AD = new StreamWriter(NombreArchivo, false, Encoding.UTF8);

                AD.WriteLine("Listado de Socios por Barrio");
                AD.WriteLine("DNI;Nombre;Deuda");

                cantidad = 0;
                totalDeuda = 0;

                while (DR.Read())
                {
                    if (DR.GetInt32(3) == IdBarrio)
                    {
                        AD.Write(DR.GetInt32(0));
                        AD.Write(";");
                        AD.Write(DR.GetString(1));
                        AD.Write(";");
                        AD.WriteLine(DR.GetDecimal(5));

                        cantidad++;
                        totalDeuda = totalDeuda + DR.GetDecimal(5);
                    }
                }

                AD.WriteLine();
                AD.Write("Cantidad de socios:;;");
                AD.WriteLine(cantidad);
                AD.Write("Deuda total:;;");
                AD.WriteLine(totalDeuda);

                DR.Close();
                AD.Close();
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


        public void ImprimirBarrio(PrintPageEventArgs reporte, Int32 IdBarrio)
        {
            try
            {
                Font LetraTitulo1 = new Font("Arial", 20);
                Font LetraTitulo2 = new Font("Arial", 12);
                Font LetraTexto = new Font("Arial", 8);

                Int32 f = 200;

                reporte.Graphics.DrawString("Listado de Socios por Barrio",
                    LetraTitulo1, Brushes.Red, 100, 100);

                reporte.Graphics.DrawString("DNI",
                    LetraTitulo2, Brushes.Blue, 100, 180);

                reporte.Graphics.DrawString("Nombre del socio",
                    LetraTitulo2, Brushes.Blue, 250, 180);

                reporte.Graphics.DrawString("Deuda",
                    LetraTitulo2, Brushes.Blue, 450, 180);

                conexion.ConnectionString = CadenaConexion;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = Tabla;

                adaptador = new OleDbDataAdapter(comando);

                DataSet DS = new DataSet();
                adaptador.Fill(DS, Tabla);

                if (DS.Tables[Tabla].Rows.Count > 0)
                {
                    foreach (DataRow fila in DS.Tables[Tabla].Rows)
                    {
                        if (Convert.ToInt32(fila[3]) == IdBarrio)
                        {
                            reporte.Graphics.DrawString(
                                fila[0].ToString(),
                                LetraTexto, Brushes.Black, 100, f);

                            reporte.Graphics.DrawString(
                                fila[1].ToString(),
                                LetraTexto, Brushes.Black, 250, f);

                            reporte.Graphics.DrawString(
                                fila[5].ToString(),
                                LetraTexto, Brushes.Black, 450, f);

                            f = f + 15;
                        }
                    }
                }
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

        




    }
}

