using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Alexandria.Models
{
    public class ListaDesejo
    {
        private int cd_lista;
        private int cd_usuario;
        private int cd_livro;

      
        public void setCdLista(int _cd_lista) { cd_lista = _cd_lista; }
        public int getCdLista() { return cd_lista; }

        public void setCdUsuario(int _cd_usuario) { cd_usuario = _cd_usuario; }
        public int getCdUsuario() { return cd_usuario; }

        public void setCdLivro(int _cd_livro) { cd_livro = _cd_livro; }
        public int getCdLivro() { return cd_livro; }
    }
}
