int[] arr = { 3,4,1,6,6,2 };
int[] countOfArrElements = { 0, 0, 0, 0, 0, 0, 0 };
countOfArrElements[0] = 3;
int missingDigit =0, repeatingDigit=0;
for(int i = 0; i < arr.Length; i++)
{
    countOfArrElements[arr[i]]++;
}
//for(int i = countOfArrElements.Length-1;i > 1; i--)
//{
//    if (countOfArrElements[i] == 0)
//        missingDigit = i;
//    if (countOfArrElements[i] == 2)
//        repeatingDigit = i;
//}
missingDigit = Array.IndexOf(countOfArrElements, 0);
repeatingDigit = Array.IndexOf(countOfArrElements, 2);
Console.WriteLine("Missing digit: " + missingDigit.ToString());
Console.WriteLine("Repeating digit: " + repeatingDigit.ToString()); 