module Lab05.Zadanie3

let run() =
    let rec permutations list =
        match list with
        | [] -> [ [] ]
        | _ ->
            list
            |> List.collect (fun x ->
                let rest = List.filter ((<>) x) list
                permutations rest
                |> List.map (fun p -> x :: p)
            )
    
    printfn "Permutacje: %A" (permutations [1; 2; 3])