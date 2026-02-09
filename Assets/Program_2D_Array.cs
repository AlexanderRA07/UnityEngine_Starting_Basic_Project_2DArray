using UnityEngine;

public class Program_2D_Array : MonoBehaviour
{
    int[,] array = new int[5, 5];

    void Start()
    {
        FillArray();
        PrintArray();
        PrintArrayReverse();
        PrintMinAndMax();
    }

    void FillArray()
    {
        int num = 1;

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                array[i, j] = num;
                num++;
            }
        }
    }

    void PrintArray()
    {
        Debug.Log("Normal order:");

        for (int i = 0; i < 5; i++)
        {
            string row = "";

            for (int j = 0; j < 5; j++)
            {
                row += array[i, j] + " ";
            }

            Debug.Log(row);
        }
    }

    void PrintArrayReverse()
    {
        Debug.Log("Reverse order:");

        for (int i = 4; i >= 0; i--)
        {
            string row = "";

            for (int j = 4; j >= 0; j--)
            {
                row += array[i, j] + " ";
            }

            Debug.Log(row);
        }
    }

    void PrintMinAndMax()
    {
        int min = array[0, 0];
        int max = array[0, 0];

        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (array[i, j] < min)
                    min = array[i, j];

                if (array[i, j] > max)
                    max = array[i, j];
            }
        }

        Debug.Log("Minimum value: " + min);
        Debug.Log("Maximum value: " + max);
    }
}
