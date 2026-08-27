namespace Crud_Operation_with_DTO_s.DTO.Request
{
    public class ProductRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class ProductRequestUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
