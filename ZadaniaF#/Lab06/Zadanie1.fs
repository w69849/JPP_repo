module Lab06.Zadanie1

open System

let run() =
    printf "Podaj tekst: "
    let text = Console.ReadLine()

    // Liczba słów
    let wordsCount =
        text.Split([|' '; '\t'; '\n'|], StringSplitOptions.RemoveEmptyEntries)
        |> Array.length

    // Liczba znaków bez spacji
    let charsCount =
        text
        |> Seq.filter (fun c -> c <> ' ')
        |> Seq.length

    printfn "Liczba słów: %d" wordsCount
    printfn "Liczba znaków (bez spacji): %d" charsCount