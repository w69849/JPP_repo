module Lab06.Zadanie5

open System

let run() =
    let longestWord (text: string) =
        text.Split([|' '; '\t'; '\n'|], StringSplitOptions.RemoveEmptyEntries)
        |> Array.maxBy (fun word -> word.Length)

    printf "Podaj tekst: "
    let input = Console.ReadLine()

    if String.IsNullOrWhiteSpace(input) then
        printfn "Nie podano tekstu."
    else
        let word = longestWord input
        printfn "Najdłuższe słowo: %s" word
        printfn "Długość słowa: %d" word.Length