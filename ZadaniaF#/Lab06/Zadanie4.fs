module Lab06.Zadanie4

open System

let run() =
    let formatEntry (input: string) =
        let parts = input.Split(';', StringSplitOptions.RemoveEmptyEntries)
        if parts.Length <> 3 then
            None
        else
            let firstName = parts.[0].Trim()
            let lastName  = parts.[1].Trim()
            let age       = parts.[2].Trim()
            Some (sprintf "%s, %s (%s lat)" lastName firstName age)

    let rec readInputs acc =
        printf "Podaj dane w formacie \"imię; nazwisko; wiek\" (kliknij enter, aby wprowadzić kolejne dane; zostaw puste,
            aby zakończyć wprowadzanie): "
        let line = Console.ReadLine()

        if String.IsNullOrWhiteSpace(line) then
            List.rev acc
        else
            readInputs (line :: acc)

    let inputs = readInputs []

    let results =
        inputs
        |> List.choose formatEntry

    printfn "\nPrzekształcone dane:"
    results |> List.iter (printfn "%s")