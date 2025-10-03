const readline = require("readline");

const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

function quickSort(arr) {
    if (arr.length <= 1) return arr;
    let pivot = arr[arr.length - 1];
    let menores = [], mayores = [];

    for (let i = 0; i < arr.length - 1; i++) {
        if (arr[i] <= pivot) menores.push(arr[i]);
        else mayores.push(arr[i]);
    }
    return [...quickSort(menores), pivot, ...quickSort(mayores)];
}

rl.question("Cuantos numeros vas a ingresar? ", (n) => {
    let count = 0;
    let arr = [];
    console.log("Ingresa los numeros:");

    rl.on("line", (input) => {
        arr.push(parseInt(input));
        count++;
        if (count == n) {
            console.log("Arreglo ordenado:", quickSort(arr));
            rl.close();
        }
    });
});
