using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_de_Alexandria.Models
{
    public class Endereco
    {
        private String cd_endereco;
        private String CEP;
        private String estado;
        private String cidade;
        private String bairro;
        private String rua;

        public void setCd_endereco(String _cd_endereco) { cd_endereco = _cd_endereco; }
        public String getCd_endereco() { return cd_endereco; }

        public void setCEP(String _CEP) { CEP = _CEP; }
        public String getCEP() { return CEP; }

        public void setEstado(String _estado) { estado = _estado; }
        public String getEstado() { return estado; }

        public void setCidade(String _cidade) { cidade = _cidade; }
        public String getCidade() { return cidade; }

        public void setBairro(String _bairro) { bairro = _bairro; }
        public String getBairro() { return bairro; }

        public void setRua(String _rua) { rua = _rua; }
        public String getRua() { return rua; }

    }

}
