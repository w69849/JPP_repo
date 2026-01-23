module Lab06.Zadanie2

open System

let run() =
    let isPalindrome (text: string) =
        let normalized =
            text.ToLower()
            |> Seq.filter Char.IsLetterOrDigit
            |> Seq.toArray

        normalized = Array.rev normalized

    printf "Podaj tekst: "
    let input = Console.ReadLine()

    if isPalindrome input then
        printfn "Podany tekst jest palindromem."
    else
        printfn "Podany tekst NIE jest palindromem."
