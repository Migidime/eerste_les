namespace opdr18 {
    internal class Auto {
        public string merk {
            get; set;
        }
        public int Id {
            get; set;
        }
        public void ToonMerk() {
            Console.WriteLine(merk);
        }
    }
}