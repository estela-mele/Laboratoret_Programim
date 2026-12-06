namespace Lab02
{
    internal class Studenti
    {
        public string Emri { get; set; } = string.Empty;
        public string Mbiemri { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Mosha { get; set; }
        public string NiveliStudimeve { get; set; } = string.Empty;
        public List<string> Interesat { get; set; } = new List<string>();
        public override string ToString() =>
            $"{Emri} {Mbiemri} ({Mosha}) - {NiveliStudimeve} - {string.Join(", ", Interesat)}";
        
    }
}
