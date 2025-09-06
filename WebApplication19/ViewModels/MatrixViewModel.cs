namespace WebApplication19.ViewModels
{
    public class MatrixViewModel
    {
        public int MatrixSize {  get; set; }

        public int[,] FirstMatrix { get; set; }
        public int[,] SecondMatrix { get; set;}
        public int[,] ResultMatrix { get; set; }
    }
}
