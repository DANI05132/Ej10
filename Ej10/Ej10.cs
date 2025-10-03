using System;

class Program {
    static void QuickSort(int[] arr, int low, int high) {
        if (low < high) {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++) {
                if (arr[j] <= pivot) {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
            int temp2 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;

            int pi = i + 1;

            QuickSort(arr, low, pi - 1);
            QuickSort(arr, pi + 1, high);
        }
    }

    static void Main() {
        Console.Write("Cuantos numeros vas a ingresar? ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];

        Console.WriteLine("Ingresa los " + n + " numeros:");
        for (int i = 0; i < n; i++)
            arr[i] = int.Parse(Console.ReadLine());

        QuickSort(arr, 0, n - 1);

        Console.Write("Arreglo ordenado: ");
        foreach (int num in arr)
            Console.Write(num + " ");
    }
}
