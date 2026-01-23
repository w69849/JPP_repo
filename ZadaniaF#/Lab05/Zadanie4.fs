module Lab05.Zadanie4

let run() =
    let rec hanoi n fromPeg toPeg auxPeg =
        if n > 0 then
            hanoi (n - 1) fromPeg auxPeg toPeg
            printfn "Przenieś krążek z %s na %s" fromPeg toPeg
            hanoi (n - 1) auxPeg toPeg fromPeg

    let hanoiIterative n =
        let totalMoves = (1 <<< n) - 1

        let pegs =
            if n % 2 = 0 then
                [|"A"; "B"; "C"|]
            else
                [|"A"; "C"; "B"|]

        for move in 1 .. totalMoves do
            let fromPeg = pegs.[(move - 1) % 3]
            let toPeg = pegs.[move % 3]
            printfn "Przenieś krążek z %s na %s" fromPeg toPeg

    printfn "Rekurencyjne rozwiązanie:"
    hanoi 3 "A" "C" "B"
    printfn "Iteracyjne rozwiązanie:"
    hanoiIterative 3
