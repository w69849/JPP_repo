module Lab04.Zadanie3

let run() = 

    printfn "Podaj rozmiar listy liczb: "
    let input = System.Console.ReadLine()
    let number = int input

    printfn "Podaj %d liczb:" number

    let nums = System.Collections.Generic.List<int>()

    for i in 1 .. number do
        let mutable parsed = false

        while not parsed do
            let s = System.Console.ReadLine()
            let mutable v = 0

            if System.Int32.TryParse(s, &v) then
                nums.Add(v)
                parsed <- true
            else
                printfn "Nieprawidłowa liczba, spróbuj ponownie."

    let numbers = nums |> Seq.toList

    let positiveCount = numbers |> List.filter (fun x -> x > 0) |> List.length
    let squares = numbers |> List.map (fun x -> x * x)
    let sum = numbers |> List.fold (fun acc x -> acc + x) 0

    printfn "Wczytane liczby: %A" numbers
    printfn "Liczba dodatnich: %d" positiveCount
    printfn "Kwadraty liczb: %A" squares
    printfn "Suma liczb: %d" sum