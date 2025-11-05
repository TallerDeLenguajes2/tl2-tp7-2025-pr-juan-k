using Microsoft.Data.Sqlite;


public class ProductosRepository
{
    private string stringConnection = "Data Source = /DB/Tienda2";
    public ProductosRepository()
    {

    }
    //NUEVO
    public void addNewProducto(string desccipcion, float precio)
    {
        string sentenciaSQL = $"INSERT INTO Productos(Descripcion,Precio) VALUES (@Descripcion,@Precio)";
        using (SqliteConnection connectionDB = new SqliteConnection(stringConnection))
        {
            connectionDB.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connectionDB))
            {
                commandDB.Parameters.AddWithValue("@Descripcion", desccipcion);
                commandDB.Parameters.AddWithValue("@Precio", precio);
                commandDB.ExecuteNonQuery();
            }
            connectionDB.Close();
        }
    }
    //ACTUALIZAAR
    public bool upbdateProduc(int idSelec, string descripcionP, float precioP)
    {
        string sentensiaSQL = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @id"; ;
        int encontrado = 0;

        using (SqliteConnection connection = new SqliteConnection(stringConnection))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentensiaSQL, connection))
            {
                commandDB.Parameters.Add(new SqliteParameter("@Descripcion", descripcionP));
                commandDB.Parameters.Add(new SqliteParameter("@Precio", precioP));
                commandDB.Parameters.Add(new SqliteParameter("@id", idSelec));
                encontrado = commandDB.ExecuteNonQuery();

            }
            connection.Close();

        }
        return encontrado > 0;
    }

    //LISTAR
    public List<Productos> productosList()
    {
        List<Productos> productosLista = new List<Productos>();
        //sentencia
        string sentenciaSQL = "SELECT * FROM Productos";
        using (SqliteConnection connectionDB = new SqliteConnection(stringConnection))
        {
            connectionDB.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connectionDB))
            using (SqliteDataReader reader = commandDB.ExecuteReader())
            {
                while (reader.Read())
                {
                    Productos prod = new Productos();
                    prod.idProducto = Convert.ToInt32(reader["idProducto"]);
                    prod.Descripcion = reader["Descripcion"].ToString();
                    prod.Precio = Convert.ToSingle(reader["Precio"]);
                    productosLista.Add(prod);
                }
            }
            connectionDB.Close();

        }
        return productosLista;
    }//fin productoLIst
    //BUSCAR 1
    public Productos buscar(int idP)
    {
        Productos productoID = new Productos();
        string sentenciaSQL = "SELECT * FROM Productos WHERE idProducto = @id";
        using (SqliteConnection connection = new SqliteConnection(stringConnection))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connection))
            {
                commandDB.Parameters.Add(new SqliteParameter("@id", idP));


                using (var encontrado = commandDB.ExecuteReader())
                {
                    if (encontrado.Read())
                    {
                        productoID.idProducto = Convert.ToInt32(encontrado["idProducto"]);
                        productoID.Descripcion = Convert.ToString(encontrado["Descripcion"]);
                        productoID.Precio = Convert.ToSingle(encontrado["Precio"]);
                       
                    }
                }


            }
            connection.Close();
            return productoID;
            
        }
    }
    //ELIMINAR
    public bool deleteProducto(int idP)
    {
        int encontrado = 0;
        string sentenciaSQL = "DELETE FROM Productos WHERE idProducto = @id ";
        using (SqliteConnection connection = new SqliteConnection(stringConnection))
        {
            connection.Open();
            using (SqliteCommand commandDB = new SqliteCommand(sentenciaSQL, connection))
            {
                commandDB.Parameters.Add(new SqliteParameter("@id", idP));
                encontrado = commandDB.ExecuteNonQuery();
            }
            connection.Close();
        }
        return encontrado > 0;
    }
    
    

}