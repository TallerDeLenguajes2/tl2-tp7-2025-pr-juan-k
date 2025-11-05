using Microsoft.Data.Sqlite;

public class PresupuestosRepository
{
    private string urlDB = "Data Source=DB/Tienda2";
    public PresupuestosRepository()
    {

    }
    //nuevo
    public void newPresupuesto(Presupuestos presupuesto)
    {

        string sentenciaSQL = "INSERT INTO PresupuestoS(NombreDestinatario,FechaCreacion) VALUES (@nombre,@fecha)";
        using (SqliteConnection connection = new SqliteConnection(urlDB))
        {
            connection.Open();
            using (SqliteCommand command = new SqliteCommand(sentenciaSQL, connection))
            {
                command.Parameters.Add(new SqliteParameter("@nombre", presupuesto.NombreDestinatario));
                command.Parameters.Add(new SqliteParameter("@fecha", presupuesto.FechaCreacion));
                command.ExecuteNonQuery();
            }
            connection.Close();
        }

    }
    //listar los presupuestos
    public List<Presupuestos> getPresupuestos()
    {
        List<Presupuestos> lista = new List<Presupuestos>();
        string sentenciaSQL = "SELECT * FROM Presupuestos";

        using (SqliteConnection connection = new SqliteConnection(urlDB))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connection))
            {
                using (var reader = commandDB.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Presupuestos pres = new Presupuestos();
                        pres.IdPresupuesto = Convert.ToInt32(reader["IdPresupuesto"]);
                        pres.NombreDestinatario = Convert.ToString(reader["NombreDestinatario"]);
                        pres.FechaCreacion = Convert.ToString(reader["FechaCreacion"]);
                        lista.Add(pres);
                    }
                }


            }
            connection.Close();
        }
        return lista;
    }
    //buscar por ID
    public PresupuestosDetalle presupuestoPoId(int idP)
    {
        PresupuestosDetalle presupuestoId = new PresupuestosDetalle();
        string sentenciaSQL = "SELECT * FROM PresupuestosDetalle WHERE idPresupuesto = @id";

        using (SqliteConnection connection = new SqliteConnection(urlDB))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connection))
            {
                commandDB.Parameters.Add(new SqliteParameter("@id", idP));
                using (var encontrado = commandDB.ExecuteReader())
                {
                    if (encontrado.Read())
                    {
                        presupuestoId.idPresupuesto = Convert.ToInt32(encontrado["idPresupuesto"]);
                        presupuestoId.idProducto = Convert.ToInt32(encontrado["idProducto"]);
                        presupuestoId.cantidad = Convert.ToInt32(encontrado["Cantidad"]);

                        return presupuestoId;
                    }
                    else
                    {
                        return presupuestoId;
                    }
                }


            }

        }
    }
    //add presupuesto
    public bool addPresupuesto(int presupuestoP,int productoP,int cantidadP)
    {
        string sentenciaProducto = "SELECT idProducto FROM Productos WHERE idProducto = @id";
        string sentenciaPresupuesto = "SELECT idPresupuesto FROM Presupuestos WHERE idPresupuesto = @idPres";
        string sentenciaPresupuestoAdd = "INSERT INTO PresupuestosDetalle(idPresupuesto,idProducto,Cantidad) VALUES (@presupuesto,@producto,@cantidad)";
        
        bool agregado = false;

        using (SqliteConnection connection = new SqliteConnection(urlDB))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaProducto,connection))
            {
                commandDB.Parameters.Add(new SqliteParameter("@id", productoP));
                using (var encontrado = commandDB.ExecuteReader())
                {
                    
                    //si existe producto
                    if (encontrado.Read())
                    {
                        //si existe presupuesto
                        using (SqliteCommand commandDB1 = new SqliteCommand(sentenciaPresupuesto,connection))
                        {
                            commandDB1.Parameters.Add(new SqliteParameter("@idPres",presupuestoP));
                            using (var encontradoPresu = commandDB1.ExecuteReader())
                            {
                                if (encontradoPresu.Read())
                                {
                                    //Add presupuesto detalle
                                    using (SqliteCommand commandDB2 = new SqliteCommand(sentenciaPresupuestoAdd, connection))
                                    {
                                        commandDB2.Parameters.Add(new SqliteParameter("@presupuesto",presupuestoP));
                                        commandDB2.Parameters.Add(new SqliteParameter("@producto", productoP));
                                        commandDB2.Parameters.Add(new SqliteParameter("@cantidad", cantidadP));
                                        commandDB2.ExecuteNonQuery();
                                    }
                                    agregado = true;
                                    return agregado;
                                }else
                                {
                                    return agregado;
                                }
                            }
                        }
                        
                        
                    }else
                    {
                        return agregado; 
                    }
                }
            }
        }
    }

}