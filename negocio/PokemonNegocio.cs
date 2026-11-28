using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Net;
using Dominio;
using negocio;
using System.Diagnostics;


namespace negocio

{
    public class PokemonNegocio
    {
        //en esta clase creo los metodos de acceso a datos para los pokemons usando ado
        //CADA clase de objetos(en DB se dice entidad), ej persona, auto, factura LA QUE SEA, cada una de ellas va a tener
        //su clase Negocio (como esta) para conexion a DB.

        public List<Pokemon> listar()
        {
            List<Pokemon> lista = new List<Pokemon>();
            SqlConnection conexion = new SqlConnection();//con esto le digo que me quiero conectar
            SqlCommand comando = new SqlCommand();//para realizar acciones
            SqlDataReader lector;//albergo/alojo el set de datos aca. NO lo instancio (como alos de arriba) porque cuando realice las
                                 //lecturas ya voy a obtener instancias de objetos de tipo SqlDataReader
            try
            {
                //ahora configuramos la cadena de conexion en este orden: servidor; DB; como me conecto (seguridad integrada q es la q usamos
                //o con SQL server autentication pero para eso hay q crear user y passw en el motor sql)

                conexion.ConnectionString = "server=.\\SQLEXPRESS; database=POKEDEX_DB; integrated security=true ";

                //configuramos las acciones. Aca usamos Text(inyecto una sentenciaSql) o StoredProcedure(para ejecutar una funcion q esta en la DB) el otro ni se usa.
                comando.CommandType = System.Data.CommandType.Text;
                //ahora siguiendo con comando le decimos cual es el texto de la consulta sql (la copio y pego de sql):
                comando.CommandText = "select Numero as num, Nombre, P.Descripcion,UrlImagen, E.Descripcion as Tipo, D.Descripcion Debilidad,P.IdTipo ,P.IdDebilidad, P.Id from POKEMONS P, ELEMENTOS E, ELEMENTOS D where E.Id=P.IdTipo and D.Id=P.IdDebilidad and P.Activo = 1";
                //ahora ejecuto el comando en esa conexion
                comando.Connection = conexion;

                //abro la conexion:
                conexion.Open();
                lector= comando.ExecuteReader();

                //a ese lector lo voy a tener que ir leyendo con los datos que tiene adentro

                while (lector.Read())//esto recorre las filas/registros de la tabla almacenada en lector, por cada linea un
                                     //pokemon con sus atributos
                {
                    Pokemon aux = new Pokemon();
                    aux.Id = (int)lector["Id"];
                    aux.Numero = lector.GetInt32(0); //esta es una forma de leerlo, tengo q poner el get con eltipo de dato q esta
                                                     //definido en la tabla y la posicion en el que lo puse en CommandText
                    aux.Nombre = (string)lector["Nombre"];//esta es otra forma de leerlo, aclarando el tipo
                    aux.Descripcion = (string)lector["Descripcion"];
                    if (!(lector["UrlImagen"] is DBNull))
                        aux.UrlImagen = (string)lector["UrlImagen"];
                    //instancio un elemento pq deberia tener un constructor para Pokemon y q el mismo nazca con un elementeo, pero no lo tengo
                    aux.Tipo = new Elemento();
                    aux.Tipo.Id = (int)lector["IdTipo"];
                    aux.Tipo.Descripcion = (string)lector["Tipo"];
                    aux.Debilidad = new Elemento();
                    aux.Debilidad.Id = (int)lector["IdDebilidad"];
                    aux.Debilidad.Descripcion = (string)lector["Debilidad"];


                    lista.Add(aux);

                }
                conexion.Close();
                return lista;
            }
            catch (Exception)
            {

                throw;
            }
          
        }

        public void Agregar(Pokemon nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("Insert into POKEMONS (Numero, Nombre, Descripcion, Activo,IdTipo, IdDebilidad, UrlImagen )values(" + nuevo.Numero + ", '"+ nuevo.Nombre +"', '"+ nuevo.Descripcion + "', 1, @IdTipo,  @IdDebilidad, @UrlImagen)\r\n");//forma medio artesanal de inyectar.
                datos.setearParametro("@IdTipo", nuevo.Tipo.Id);
                datos.setearParametro("@IdDebilidad", nuevo.Debilidad.Id);
                datos.setearParametro("@UrlImagen", nuevo.UrlImagen);
                datos.ejecutarAccion();

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.cerrarConexion();

            }
        }
        public void modificar(Pokemon poke)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("update POKEMONS set Numero=@numero, Nombre=@nombre, Descripcion=@descripcion, UrlImagen=@img, IdTipo=@idTipo, IdDebilidad=@idDebilidad where Id=@id ");
                datos.setearParametro("@numero", poke.Numero);
                datos.setearParametro("nombre", poke.Nombre);
                datos.setearParametro("@descripcion", poke.Descripcion);
                datos.setearParametro("@img", poke.UrlImagen);
                datos.setearParametro("@idTipo", poke.Tipo);
                datos.setearParametro("@idDebilidad", poke.Debilidad);
                datos.setearParametro("@id", poke.Id);

                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(int id) 
        {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.setearConsulta("\r\ndelete from POKEMONS where Id=@Id");
                datos.setearParametro("@Id",id);
                datos.ejecutarAccion();
                
            }
            catch (Exception ex)
            {

                throw ex;
            }
          
        }

        public void eliminarLogico(int id)
        {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.setearConsulta("update POKEMONS set Activo=0 where Id=@Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Pokemon> filtrar(string campo, string criterio, string filtro)
        {
            List<Pokemon> lista = new List<Pokemon>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                string consulta = ("select Numero as num, Nombre, P.Descripcion,UrlImagen, E.Descripcion as Tipo, D.Descripcion Debilidad,P.IdTipo ,P.IdDebilidad, P.Id from POKEMONS P, ELEMENTOS E, ELEMENTOS D where E.Id=P.IdTipo and D.Id=P.IdDebilidad and P.Activo = 1 and ");
                if (campo == "Número")
                {
                    switch (criterio)
                    {
                        case "Mayor a":
                            consulta += "Numero > " + filtro;
                            break;
                        case "Menor a":
                            consulta += "Numero < " + filtro;
                            break;
                        default:
                            consulta += "Numero = " + filtro;
                            break;
                    }
                }
                else if (campo == "Nombre")
                {
                    switch (criterio)
                    {
                        case "Comienza con":
                            consulta += "Nombre like '" + filtro + "%'";
                            break;
                        case "Termina con":
                            consulta += "Nombre like '%" + filtro + "'";
                            break;
                        default:
                            consulta += "Nombre like '%" + filtro + "%'";
                            break;
                    }
                }
                else
                {
                    switch (criterio)
                    {
                        case "Comienza con":
                            consulta += "P.Descripcion like '" + filtro + "%' ";
                            break;
                        case "Termina con":
                            consulta += "P.Descripcion like '%" + filtro + "' ";
                            break;
                        default:
                            consulta += "P.Descripcion like '%" + filtro + "%'";
                            break;
                    }
                }
                datos.setearConsulta(consulta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())//esto recorre las filas/registros de la tabla almacenada en lector, por cada linea un
                                           //pokemon con sus atributos
                {
                    Pokemon aux = new Pokemon();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.Numero = datos.Lector.GetInt32(0); //esta es una forma de leerlo, tengo q poner el get con eltipo de dato q esta
                                                     //definido en la tabla y la posicion en el que lo puse en CommandText
                    aux.Nombre = (string)datos.Lector["Nombre"];//esta es otra forma de leerlo, aclarando el tipo
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    if (!(datos.Lector["UrlImagen"] is DBNull))
                        aux.UrlImagen = (string)datos.Lector["UrlImagen"];
                    //instancio un elemento pq deberia tener un constructor para Pokemon y q el mismo nazca con un elementeo, pero no lo tengo
                    aux.Tipo = new Elemento();
                    aux.Tipo.Id = (int)datos.Lector["IdTipo"];
                    aux.Tipo.Descripcion = (string)datos.Lector["Tipo"];
                    aux.Debilidad = new Elemento();
                    aux.Debilidad.Id = (int)datos.Lector["IdDebilidad"];
                    aux.Debilidad.Descripcion = (string)datos.Lector["Debilidad"];


                    lista.Add(aux);

                }
                return lista;
            }

            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
