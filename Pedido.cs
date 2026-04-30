namespace ProjetoPedido{
    class Pedido{

        public string NomeCliente { get; set; }

        public string Produto { get; set; }

        public double Preco { get; set; }

        
        public Pedido(string nomeCliente, string produto, double preco)
        {
            NomeCliente = nomeCliente; 
            Produto = produto;
            Preco = preco;
        }
    }
}