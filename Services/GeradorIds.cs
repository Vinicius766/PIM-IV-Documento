using System;

namespace PIM_Nutricao.Services
{
    public static class GeradorIds
    {
        public static int GerarIdPedido()
        {
            DateTime inicioDoAno = new DateTime(DateTime.Now.Year, 1, 1);
            return (int)(DateTime.Now - inicioDoAno).TotalSeconds;
        }
    }
}
