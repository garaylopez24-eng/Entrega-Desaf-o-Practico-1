namespace WinFormsApp1
{
    public class Prestamo
    {
        public Usuario Usuario { get; set; }
        public Libro Libro { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; } // Puede ser nula si aún no se devolvió

        public Prestamo(Usuario usuario, Libro libro, DateTime fechaPrestamo)
        {
            Usuario = usuario;
            Libro = libro;
            FechaPrestamo = fechaPrestamo;
            FechaDevolucion = null;
        }
    }
}
