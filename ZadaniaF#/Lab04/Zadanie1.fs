module Lab04.Zadanie1

let run() =
    printfn "Ile liczb chcesz wprowadzić?"

    let input = System.Console.ReadLine()
    let n = int input

    if n <= 0 then
        printfn "Błędna wartość!"
    else
        let numbers = System.Collections.Generic.List<int>()
        
        while numbers.Count < n do
            printfn "Podaj liczbę:"
            let input2 = System.Console.ReadLine()
            let mutable v = 0
                
            if not (System.Int32.TryParse(input2, &v)) then
                printfn "Nieprawidłowa liczba! Spróbuj ponownie."
            else
                numbers.Add(v)

        let numbersList = numbers |> Seq.toList
        let total = List.sum numbersList
        printfn "Suma wprowadzonych liczb to: %d" total
        let average = float total / float n
        printfn "Średnia wprowadzonych liczb to: %f" average
        let maxNumber = List.max numbersList
        printfn "Największa wprowadzona liczba to: %d" maxNumber
        let minNumber = List.min numbersList
        printfn "Najmniejsza wprowadzona liczba to: %d" minNumber