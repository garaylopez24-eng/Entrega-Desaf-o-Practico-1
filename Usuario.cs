public class Usuario
{
    public string Nombre { get; set; }
    public string ID { get; set; }
    public string Rol { get; set; }

    public Usuario(string nombre, string id, string rol)
    {
        Nombre = nombre;
        ID = id;
        Rol = rol;
    }
}

