module Lab05.Zadanie5

let run() =
    let rec quickSort list =
        match list with
        | [] -> []
        | pivot :: rest ->
            let smaller = rest |> List.filter (fun x -> x <= pivot)
            let larger  = rest |> List.filter (fun x -> x > pivot)
            quickSort smaller @ [pivot] @ quickSort larger

    let quickSortIter list =
        let rec loop stack acc =
            match stack with
            | [] -> List.rev acc
            | [] :: rest ->
                loop rest acc
            | [x] :: rest ->
                loop rest (x :: acc)
            | (pivot :: tail) :: rest ->
                let smaller = tail |> List.filter (fun x -> x <= pivot)
                let larger  = tail |> List.filter (fun x -> x > pivot)

                // Order matters: smaller first, then pivot, then larger
                loop (smaller :: [pivot] :: larger :: rest) acc

        loop [list] []

    quickSort [3; 6; 8; 10; 1; 2; 1] |> printfn "QuickSort rekurencyjny: %A"
    quickSortIter [3; 6; 8; 10; 1; 2; 1] |> printfn "QuickSort iteracyjny: %A"