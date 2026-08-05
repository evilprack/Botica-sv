using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using wbds.Models;

namespace wbds.Helpers
{
    // Helper ligero para llamar a los stored procedures definidos en la base BDFarmacia.
    // Se inyecta IConfiguration y usa la cadena "DefaultConnection" del appsettings.json
    public class AdoHelper
    {
        private readonly string _connectionString;

        public AdoHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<Rol> GetRoles()
        {
            var lista = new List<Rol>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarRoles", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Rol
                        {
                            IdRol = rdr.GetInt32(rdr.GetOrdinal("IdRol")),
                            NombreRol = rdr.GetString(rdr.GetOrdinal("NombreRol"))
                        });
                    }
                }
            }
            return lista;
        }

        // Roles - CRUD using direct SQL (Rol table has no Estado column in DB script)
        public void InsertarRol(Rol r)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("INSERT INTO Rol (NombreRol) VALUES (@NombreRol)", conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@NombreRol", r.NombreRol ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarRol(Rol r)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("UPDATE Rol SET NombreRol = @NombreRol WHERE IdRol = @IdRol", conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@NombreRol", r.NombreRol ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdRol", r.IdRol);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarRol(int idRol)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("DELETE FROM Rol WHERE IdRol = @IdRol", conn))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@IdRol", idRol);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // USUARIOS
        public List<Usuario> GetUsuarios()
        {
            var lista = new List<Usuario>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarUsuarios", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            CodU = rdr["CodU"].ToString(),
                            NomU = rdr["NomU"].ToString(),
                            PassU = rdr["PassU"].ToString(),
                            IdRol = Convert.ToInt32(rdr["IdRol"]),
                            NombreRol = rdr["NombreRol"].ToString(),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public Usuario GetUsuarioPorId(string codU)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ObtenerUsuarioPorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodU", codU ?? (object)DBNull.Value);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Usuario
                        {
                            CodU = rdr["CodU"].ToString(),
                            NomU = rdr["NomU"].ToString(),
                            PassU = rdr["PassU"].ToString(),
                            IdRol = Convert.ToInt32(rdr["IdRol"]),
                            NombreRol = rdr["NombreRol"].ToString(),
                            Estado = true
                        };
                    }
                }
            }
            return null;
        }

        public void InsertarUsuario(Usuario u)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_InsertarUsuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodU", u.CodU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NomU", u.NomU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PassU", u.PassU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarUsuario(Usuario u)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ActualizarUsuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodU", u.CodU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NomU", u.NomU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PassU", u.PassU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarUsuario(string codU)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_EliminarUsuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodU", codU ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> GetUsuariosInactivos()
        {
            var lista = new List<Usuario>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarUsuariosInactivos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Usuario
                        {
                            CodU = rdr["CodU"].ToString(),
                            NomU = rdr["NomU"].ToString(),
                            PassU = rdr["PassU"].ToString(),
                            IdRol = Convert.ToInt32(rdr["IdRol"]),
                            NombreRol = rdr["NombreRol"].ToString(),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public void ReactivarUsuario(string codU)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ReactivarUsuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodU", codU ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Usuario ValidateUser(string nomU, string passU)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ValidarUsuario", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@NomU", nomU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PassU", passU ?? (object)DBNull.Value);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Usuario
                        {
                            CodU = rdr["CodU"].ToString(),
                            NomU = rdr["NomU"].ToString(),
                            IdRol = Convert.ToInt32(rdr["IdRol"]),
                            NombreRol = rdr["NombreRol"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public List<Laboratorio> GetLaboratorios()
        {
            var lista = new List<Laboratorio>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarLaboratorios", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Laboratorio
                        {
                            CODL = rdr["CODL"].ToString(),
                            NOML = rdr["NOML"].ToString(),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public Laboratorio GetLaboratorioPorId(string codl)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ObtenerLaboratorioPorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODL", codl ?? (object)DBNull.Value);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Laboratorio { CODL = rdr["CODL"].ToString(), NOML = rdr["NOML"].ToString(), Estado = true };
                    }
                }
            }
            return null;
        }

        public void InsertarLaboratorio(Laboratorio l)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_InsertarLaboratorio", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODL", l.CODL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NOML", l.NOML ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarLaboratorio(Laboratorio l)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ActualizarLaboratorio", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODL", l.CODL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@NOML", l.NOML ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarLaboratorio(string codl)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_EliminarLaboratorio", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODL", codl ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Laboratorio> GetLaboratoriosInactivos()
        {
            var lista = new List<Laboratorio>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarLaboratoriosInactivos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Laboratorio { CODL = rdr["CODL"].ToString(), NOML = rdr["NOML"].ToString(), Estado = Convert.ToBoolean(rdr["Estado"]) });
                    }
                }
            }
            return lista;
        }

        public void ReactivarLaboratorio(string codl)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ReactivarLaboratorio", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODL", codl ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Presentacion> GetPresentaciones()
        {
            var lista = new List<Presentacion>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarPresentaciones", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Presentacion
                        {
                            CODP = rdr["CODP"].ToString(),
                            DESP = rdr["DESP"].ToString(),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public Presentacion GetPresentacionPorId(string codp)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ObtenerPresentacionPorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODP", codp ?? (object)DBNull.Value);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Presentacion { CODP = rdr["CODP"].ToString(), DESP = rdr["DESP"].ToString(), Estado = true };
                    }
                }
            }
            return null;
        }

        public void InsertarPresentacion(Presentacion p)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_InsertarPresentacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODP", p.CODP ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DESP", p.DESP ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarPresentacion(Presentacion p)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ActualizarPresentacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODP", p.CODP ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DESP", p.DESP ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarPresentacion(string codp)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_EliminarPresentacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODP", codp ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Presentacion> GetPresentacionesInactivos()
        {
            var lista = new List<Presentacion>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarPresentacionesInactivas", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Presentacion { CODP = rdr["CODP"].ToString(), DESP = rdr["DESP"].ToString(), Estado = Convert.ToBoolean(rdr["Estado"]) });
                    }
                }
            }
            return lista;
        }

        public void ReactivarPresentacion(string codp)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ReactivarPresentacion", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODP", codp ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<Medicamento> GetMedicamentos()
        {
            var lista = new List<Medicamento>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarMedicamentos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Medicamento
                        {
                            CODM = rdr["CODM"].ToString(),
                            DESM = rdr["DESM"].ToString(),
                            FECHA = rdr.IsDBNull(rdr.GetOrdinal("FECHA")) ? (DateTime?)null : rdr.GetDateTime(rdr.GetOrdinal("FECHA")),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public Medicamento GetMedicamentoPorId(string codm)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ObtenerMedicamentoPorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", codm ?? (object)DBNull.Value);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new Medicamento { CODM = rdr["CODM"].ToString(), DESM = rdr["DESM"].ToString(), FECHA = rdr.IsDBNull(rdr.GetOrdinal("FECHA")) ? (DateTime?)null : rdr.GetDateTime(rdr.GetOrdinal("FECHA")), Estado = true };
                    }
                }
            }
            return null;
        }

        public void InsertarMedicamento(Medicamento m)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_InsertarMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", m.CODM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DESM", m.DESM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FECHA", m.FECHA ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarMedicamento(Medicamento m)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ActualizarMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", m.CODM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DESM", m.DESM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@FECHA", m.FECHA ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarMedicamento(string codm)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_EliminarMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", codm ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Medicamento> GetMedicamentosInactivos()
        {
            var lista = new List<Medicamento>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarMedicamentosInactivos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new Medicamento { CODM = rdr["CODM"].ToString(), DESM = rdr["DESM"].ToString(), FECHA = rdr.IsDBNull(rdr.GetOrdinal("FECHA")) ? (DateTime?)null : rdr.GetDateTime(rdr.GetOrdinal("FECHA")), Estado = Convert.ToBoolean(rdr["Estado"]) });
                    }
                }
            }
            return lista;
        }

        public void ReactivarMedicamento(string codm)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ReactivarMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", codm ?? (object)DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<DetalleMedicamento> GetDetalleMedicamentos()
        {
            var lista = new List<DetalleMedicamento>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarDetalleMedicamentos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new DetalleMedicamento
                        {
                            ID = Convert.ToInt64(rdr["ID"]),
                            CODM = rdr["CODM"].ToString(),
                            CODP = rdr["CODP"].ToString(),
                            CODL = rdr["CODL"].ToString(),
                            CodU = rdr["CodU"].ToString(),
                            Cant = rdr.IsDBNull(rdr.GetOrdinal("Cant")) ? 0 : Convert.ToInt32(rdr["Cant"]),
                            PCompra = rdr.IsDBNull(rdr.GetOrdinal("PCompra")) ? 0 : Convert.ToDecimal(rdr["PCompra"]),
                            PVenta = rdr.IsDBNull(rdr.GetOrdinal("PVenta")) ? 0 : Convert.ToDecimal(rdr["PVenta"]),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        // DETALLE - CRUD / INACTIVOS
        public DetalleMedicamento GetDetallePorId(long id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ObtenerDetallePorId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new DetalleMedicamento
                        {
                            ID = Convert.ToInt64(rdr["ID"]),
                            CODM = rdr["CODM"].ToString(),
                            CODP = rdr["CODP"].ToString(),
                            CODL = rdr["CODL"].ToString(),
                            CodU = rdr["CodU"].ToString(),
                            Cant = rdr.IsDBNull(rdr.GetOrdinal("Cant")) ? 0 : Convert.ToInt32(rdr["Cant"]),
                            PCompra = rdr.IsDBNull(rdr.GetOrdinal("PCompra")) ? 0 : Convert.ToDecimal(rdr["PCompra"]),
                            PVenta = rdr.IsDBNull(rdr.GetOrdinal("PVenta")) ? 0 : Convert.ToDecimal(rdr["PVenta"]),
                            Estado = true
                        };
                    }
                }
            }
            return null;
        }

        public void InsertarDetalle(DetalleMedicamento d)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_InsertarDetalleMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CODM", d.CODM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CODP", d.CODP ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CODL", d.CODL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodU", d.CodU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Cant", d.Cant);
                cmd.Parameters.AddWithValue("@PCompra", d.PCompra);
                cmd.Parameters.AddWithValue("@PVenta", d.PVenta);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarDetalle(DetalleMedicamento d)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ActualizarDetalleMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", d.ID);
                cmd.Parameters.AddWithValue("@CODM", d.CODM ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CODP", d.CODP ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CODL", d.CODL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CodU", d.CodU ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Cant", d.Cant);
                cmd.Parameters.AddWithValue("@PCompra", d.PCompra);
                cmd.Parameters.AddWithValue("@PVenta", d.PVenta);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarDetalle(long id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_EliminarDetalleMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<DetalleMedicamento> GetDetalleInactivos()
        {
            var lista = new List<DetalleMedicamento>();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ListarDetalleMedicamentosInactivos", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        lista.Add(new DetalleMedicamento
                        {
                            ID = Convert.ToInt64(rdr["ID"]),
                            CODM = rdr["CODM"].ToString(),
                            CODP = rdr["CODP"].ToString(),
                            CODL = rdr["CODL"].ToString(),
                            CodU = rdr["CodU"].ToString(),
                            Cant = rdr.IsDBNull(rdr.GetOrdinal("Cant")) ? 0 : Convert.ToInt32(rdr["Cant"]),
                            PCompra = rdr.IsDBNull(rdr.GetOrdinal("PCompra")) ? 0 : Convert.ToDecimal(rdr["PCompra"]),
                            PVenta = rdr.IsDBNull(rdr.GetOrdinal("PVenta")) ? 0 : Convert.ToDecimal(rdr["PVenta"]),
                            Estado = Convert.ToBoolean(rdr["Estado"]) 
                        });
                    }
                }
            }
            return lista;
        }

        public void ReactivarDetalle(long id)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_ReactivarDetalleMedicamento", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
