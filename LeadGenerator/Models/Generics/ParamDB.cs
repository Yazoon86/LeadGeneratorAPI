namespace LeadGenerator.Models.Generics
{
    public class ParamDB
    {
        public string Name { get => name; set => name = value; }
        private string name = "";

        public object? Value { get => paramValue; set => paramValue = value; }
        private object? paramValue = DBNull.Value;
    }
}
