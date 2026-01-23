module Lab04.Zadanie2

let run() =
    printfn "Podaj liczbę a:"
    let inputA = System.Console.ReadLine()
    let mutable a = int inputA
    printfn "Podaj liczbę b:"
    let inputB = System.Console.ReadLine()
    let mutable b = int inputB

    if a > b then
        let t= a
        a <- b
        b <- t

    let mutable even = 0
    let mutable odd = 0
    let mutable negative = 0
    let mutable positive = 0
    let mutable zero = 0
    let mutable divBy3 = 0

    for i in a .. b do
        let parity =
            if i % 2 = 0 then
                even <- even + 1
                "parzysta"
            else
                odd <- odd + 1
                "nieparzysta"

        let sign =
            if i > 0 then
                negative <- negative + 1
                "dodatnia"
            elif i < 0 then
                positive <- positive + 1
                "ujemna"
            else
                zero <- zero + 1
                "zero"
    
        let div3 =
            if i % 3 = 0 then
                divBy3 <- divBy3 + 1
                "podzielna przez 3"
            else 
                "niepodzielna przez 3"

        printfn "%d jest %s, %s, %s" i parity sign div3

    printfn "\n Parzyste: %d, Nieparzyste: %d" even odd
    printfn "\n Dodatnie: %d, Ujemne: %d, Zera: %d" positive negative zero
    printfn "\n Podzielne przez 3: %d" divBy3