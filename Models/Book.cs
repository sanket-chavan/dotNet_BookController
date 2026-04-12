namespace FirstWebApi.Models
{
    public class Book
    {
        public int ID { get; set; }

        public string Title { get; set; } = null!;

        public string Author { get; set; } = null!;

        public int YearPublished { get; set; }
        //Data Source=VRUSHABH\SQLEXPRESS;Initial Catalog=FirstApi_Data;Integrated Security=True;Pooling=False;Encrypt=False;Trust Server Certificate=False
    }
}
