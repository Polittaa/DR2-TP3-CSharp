namespace DR2_TP3
{
    public struct PosicaoVaga
    {
        public int Andar { get; set; }
        public int NumeroVaga { get; set; }

        public PosicaoVaga(int andar, int numeroVaga)
        {
            Andar = andar;
            NumeroVaga = numeroVaga;
        }
    }
}