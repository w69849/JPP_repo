module Lab06.Zadanie3

open System

let run() =
    let removeDuplicates list =
        list |> List.distinct

    printf "Podaj słowa oddzielone spacjami: "
    let input = Console.ReadLine()

    let words =
        input.Split(' ', StringSplitOptions.RemoveEmptyEntries)
        |> Array.toList

    let uniqueWords = removeDuplicates words

    printfn "Unikalne słowa:"
    uniqueWords |> List.iter (printfn "%s")