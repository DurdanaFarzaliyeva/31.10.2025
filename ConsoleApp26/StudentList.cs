namespace ConsoleApp26;

internal class StudentList
{
    private string[] students = { "Ali", "Aysel", "Kamran" };
    public string this[int index]
    {
        get
        {
                return students[index];
        }
        set
        {
            students[index] = value;
        }
    }
}
