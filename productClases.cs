class Producto
{
    private string Descripcion;
    private int Id;
    private double Precio;
    private int Stock;

    // Constructor
    public Producto(string descripcion, int id, double precio, int stock)
    {
        this.Descripcion = descripcion;
        this.Id = id;
        this.Precio = precio;
        this.Stock = stock;
    }

    // Método para descontar stock
    public void DescontarStock(int cantidad)
    {
        if (cantidad <= 0)
        {
            Console.WriteLine("\nError. La cantidad a descontar debe ser mayor que cero.");
        }
        else if (cantidad > this.Stock)
        {
            Console.WriteLine("\nError: stock insuficiente");
        }
        else
        {
            this.Stock -= cantidad;
            Console.WriteLine($"\nStock actualizado: {this.Stock}");
        }
    }

    // Getters
    public string getDescripcion() { return this.Descripcion; }
    public int getId() { return this.Id; }
    public double getPrecio() { return this.Precio; }
    public int getStock() { return this.Stock; }

    // Método para mostrar producto
    public void MostrarProducto()
    {
        Console.WriteLine("\n\t\t\tPRODUCCTO\t\t\t");
        Console.WriteLine("Descripcion de producto: " + this.Descripcion);
        Console.WriteLine("Id: " + this.Id);
        Console.WriteLine("Precio: " + this.Precio);
        Console.WriteLine("Stock: " + this.Stock);
    }

    // Setters
    public void setDescripcion(string descripcion) { this.Descripcion = descripcion; }
    public void setId(int id) { this.Id = id; }

    public void setPrecio(double precio)
    {
        if (precio < 0)
            Console.WriteLine("\nError, el precio no puede ser negativo.");
        else
            this.Precio = precio;
    }

    public void setStock(int stock)
    {
        if (stock < 0)
            Console.WriteLine("\nError, el stock no puede ser negativo.");
        else
            this.Stock = stock;
    }

    // Destructor
    ~Producto()
    {
        Console.WriteLine("\nEl objeto producto ha sido destruido.");
    }
}
