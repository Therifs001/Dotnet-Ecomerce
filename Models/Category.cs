namespace ecommercw.Models;
public class Category
{
    public int Id { get; set; }
    public string NamaKategori { get; set; }

    public ICollection<Product> Products { get; set; }
}