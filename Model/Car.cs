namespace Cars2.Model
{
    public class Car : AudiTable
    {
        public string CarName { get; set; }
        public int Speed { get; set; }
        public int Price{ get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
