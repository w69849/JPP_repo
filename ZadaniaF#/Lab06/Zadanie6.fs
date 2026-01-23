module Lab06.Zadanie6

open System

let run() =
    printf "Podaj tekst: "
    let text = Console.ReadLine()

    printf "Podaj słowo do zamiany: "
    let oldWord = Console.ReadLine()

    printf "Podaj nowe słowo: "
    let newWord = Console.ReadLine()

    let modifiedText =
        text.Replace(oldWord, newWord)

    printfn "\nZmodyfikowany tekst:"
    printfn "%s" modifiedText