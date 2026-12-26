using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Alexandria.Models
{
    public class Livro
    {
        private int cd_livro;
        private String titulo;
        private String editora;
        private int ano;
        private String autor;
        private String edicao;
        private String genero;

        public void setCd_livro(int _cd_livro) { cd_livro = _cd_livro; }
        public int getCd_livro() { return cd_livro; }

        public void setTitulo(String _titulo) { titulo = _titulo; }
        public String getTitulo() { return titulo; }

        public void setEditora(String _editora) { editora = _editora; }
        public String getEditora() { return editora; }

        public void setAno(int _ano) { ano = _ano; }
        public int getAno() { return ano; }

        public void setAutor(String _autor) { autor = _autor; }
        public String getAutor() { return autor; }

        public void setEdicao(String _edicao) { edicao = _edicao; }
        public String getEdicao() { return edicao; }

        public void setGenero(String _genero) { genero = _genero; }
        public String getGenero() { return genero; }

    }

}
