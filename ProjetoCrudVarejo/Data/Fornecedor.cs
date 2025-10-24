using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoCrudVarejo.Data
{
    /// <summary>
    /// Representa um fornecedor com campos para razão social, nome fantasia e CNPJ.
    /// </summary>
    public class Fornecedor
    {
        private int id;
        private string razaoSocial;
        private string nomeFantasia;
        private string cnpj;

        public int GetId() => id;
        public void SetId(int id) => this.id = id;
        public string GetRazaoSocial() => razaoSocial;
        public void SetRazaoSocial(string razaoSocial) => this.razaoSocial = razaoSocial;
        public string GetNomeFantasia() => nomeFantasia;
        public void SetNomeFantasia(string nomeFantasia) => this.nomeFantasia = nomeFantasia;
        public string GetCnpj() => cnpj;
        public void SetCnpj(string cnpj) => this.cnpj = cnpj;
    }
}
