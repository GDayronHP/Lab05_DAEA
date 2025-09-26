using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DataAccess
{
    public class Cliente
    {
        public string IdCliente { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
    }

    public class ClienteDAL
    {
        private readonly string conexion = "Server=LAB1502-021\\SQLEXPRESS;Database=NeptunoDB3;User Id=userHugo;Password=123456;TrustServerCertificate=True;";

        public List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using (SqlConnection con = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_ListarClientes", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Cliente
                        {
                            IdCliente = dr["idCliente"].ToString(),
                            NombreCompañia = dr["NombreCompañia"].ToString(),
                            NombreContacto = dr["NombreContacto"].ToString(),
                            CargoContacto = dr["CargoContacto"].ToString(),
                            Direccion = dr["Direccion"].ToString(),
                            Ciudad = dr["Ciudad"].ToString(),
                            Region = dr["Region"].ToString(),
                            CodPostal = dr["CodPostal"].ToString(),
                            Pais = dr["Pais"].ToString(),
                            Telefono = dr["Telefono"].ToString(),
                            Fax = dr["Fax"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public void Insertar(Cliente c)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarCliente", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCliente", c.IdCliente);
                cmd.Parameters.AddWithValue("@NombreCompañia", c.NombreCompañia);
                cmd.Parameters.AddWithValue("@NombreContacto", c.NombreContacto);
                cmd.Parameters.AddWithValue("@CargoContacto", c.CargoContacto);
                cmd.Parameters.AddWithValue("@Direccion", c.Direccion);
                cmd.Parameters.AddWithValue("@Ciudad", c.Ciudad);
                cmd.Parameters.AddWithValue("@Region", c.Region);
                cmd.Parameters.AddWithValue("@CodPostal", c.CodPostal);
                cmd.Parameters.AddWithValue("@Pais", c.Pais);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Fax", c.Fax);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Cliente c)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_ActualizarCliente", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCliente", c.IdCliente);
                cmd.Parameters.AddWithValue("@NombreCompañia", c.NombreCompañia);
                cmd.Parameters.AddWithValue("@NombreContacto", c.NombreContacto);
                cmd.Parameters.AddWithValue("@CargoContacto", c.CargoContacto);
                cmd.Parameters.AddWithValue("@Direccion", c.Direccion);
                cmd.Parameters.AddWithValue("@Ciudad", c.Ciudad);
                cmd.Parameters.AddWithValue("@Region", c.Region);
                cmd.Parameters.AddWithValue("@CodPostal", c.CodPostal);
                cmd.Parameters.AddWithValue("@Pais", c.Pais);
                cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@Fax", c.Fax);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(string idCliente)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_EliminarCliente", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Cliente> Buscar(string filtro)
        {
            var lista = new List<Cliente>();
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_BuscarClientes", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Filtro", filtro);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = dr["IdCliente"].ToString(),
                        NombreCompañia = dr["NombreCompañia"].ToString(),
                        NombreContacto = dr["NombreContacto"].ToString(),
                        CargoContacto = dr["CargoContacto"].ToString(),
                        Direccion = dr["Direccion"].ToString(),
                        Ciudad = dr["Ciudad"].ToString(),
                        Region = dr["Region"].ToString(),
                        CodPostal = dr["CodPostal"].ToString(),
                        Pais = dr["Pais"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Fax = dr["Fax"].ToString()
                    });
                }
            }
            return lista;
        }
    }
}
