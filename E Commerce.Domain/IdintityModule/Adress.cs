namespace E_Commerce.Domain.IdintityModule
{
    public class Adress
    {
        public int Id {  get; set; }
        public string Name { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Country { get; set; }= default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; }=default!;
        public string AppuserId { get; set; } = default!;
        public AppUser AppUser { get; set; } = default!;
    }
}