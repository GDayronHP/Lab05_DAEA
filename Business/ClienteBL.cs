using DataAccess;

namespace Business
{
    public class ClienteBL
    {
        private ClienteDAL dal = new ClienteDAL();

        public List<Cliente> Listar() => dal.Listar();
        public void Insertar(Cliente c) => dal.Insertar(c);
        public void Actualizar(Cliente c) => dal.Actualizar(c);
        public void Eliminar(string idCliente) => dal.Eliminar(idCliente);
        public List<Cliente> Buscar(string filtro)
        {
            return dal.Buscar(filtro);
        }

    }
}
