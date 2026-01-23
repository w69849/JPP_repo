module Lab05.Zadanie1

let run() =
    let rec fib n =
        match n with
        | 0 -> 0
        | 1 -> 1
        | _ -> fib (n - 1) + fib (n - 2)

    let fibTail n =
        let rec helper n a b =
            match n with
            | 0 -> a
            | _ -> helper (n - 1) b (a + b)
        helper n 0 1

    printfn "Fibonnacci: %d " (fib 6)
    printfn "Fibonacci zoptymalizowany: %d " (fibTail 6)