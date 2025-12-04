class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Brand { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
    public string Currency { get; set; }
    public double Stock { get; set; }
    public string EAN { get; set; }
    public string Color { get; set; }
    public string Size { get; set; }
    public string Availability { get; set; }
    public int Internal_ID { get; set; }

    public void InserirProduto(int novoProdutoId)
    {
        this.Id = novoProdutoId;

        System.Console.Write($"\nID - {novoProdutoId}");

        System.Console.Write($"\n\nNome do produto: ");
        Name = Console.ReadLine()!;
        System.Console.Write($"Descrição: ");
        Description = Console.ReadLine()!;
        System.Console.Write($"Marca: ");
        Brand = Console.ReadLine()!;
        System.Console.Write($"Categoria: ");
        Category = Console.ReadLine()!;
        System.Console.Write($"Preço: ");
        Price = double.Parse(Console.ReadLine()!);
        System.Console.Write($"Moeda (real, dólar, euro...): ");
        Currency = Console.ReadLine()!;
        System.Console.Write($"Quantidade do produto em estoque: ");
        Stock = int.Parse(Console.ReadLine()!);
        System.Console.Write($"Código de barra do produto: ");
        EAN = Console.ReadLine()!;
        System.Console.Write($"Cor: ");
        Color = Console.ReadLine()!;
        System.Console.Write($"Tamanho: ");
        Size = Console.ReadLine()!;
        System.Console.Write($"Disponibilidade: ");
        Availability = Console.ReadLine()!;
        System.Console.Write($"ID interno do produto: ");
        Internal_ID = int.Parse(Console.ReadLine()!);
    }

    public override string ToString()
    {
        return $"\nID: {Id} | Nome: {Name} | Descrição: {Description} | Marca: {Brand} | " +
               $"\nCategoria: {Category} | Preço: {Price} {Currency} | Estoque: {Stock} | " +
               $"\nEAN: {EAN} | Cor: {Color} | Tamanho: {Size} | " +
               $"\nDisponibilidade: {Availability} | ID Interno: {Internal_ID}";
    }
}