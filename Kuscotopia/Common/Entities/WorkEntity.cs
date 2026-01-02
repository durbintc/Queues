namespace Common.Entities
{
    public class WorkEntity
    {
        public string? Type { get; set; }
        public string? Message { get; set; }
        public int? Data { get; set; }

        public override string ToString()
        {
            return Message;
            //return Name + " " + WorkType;
        }
    }
}
