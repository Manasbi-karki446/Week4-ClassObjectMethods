namespace ClassObjectMethods
{
    public class ParameterDemo
    {
       public void Increase(ref int number)
        {
            number = number + 20;
        }
       public void GetFullName(out string fullName)
        {
            fullName = "John Doe";
        }
       public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum = sum + number;
            } 
            return sum;
        } 
    }
}