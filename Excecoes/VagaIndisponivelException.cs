using System;

namespace DR2_TP3
{
    public class VagaIndisponivelException : Exception
    {
        public VagaIndisponivelException(string mensagem)
            : base(mensagem)
        {
        }
    }
}