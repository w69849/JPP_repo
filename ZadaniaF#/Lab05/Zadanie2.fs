module Lab05.Zadanie2

type BinaryTree<'a> =
    | Empty
    | Node of 'a * BinaryTree<'a> * BinaryTree<'a>

let run() =
    let rec contains x tree =
        match tree with
        | Empty -> false
        | Node(value, left, right) ->
            value = x || contains x left || contains x right

    let tree =
        Node(5,
            Node(3, Node(1, Empty, Empty), Node(4, Empty, Empty)),
            Node(8, Node(6, Empty, Empty), Node(9, Empty, Empty)))

    printfn "Wyszukiwanie rekurencyjne: %d %b" 6 (contains 6 tree)   // true
    printfn "Wyszukiwanie rekurencyjne: %d %b" 7 (contains 7 tree)   // false

    let containsIter x tree =
        let rec loop stack =
            match stack with
            | [] -> false
            | Empty :: rest -> loop rest
            | Node(value, left, right) :: rest ->
                if value = x then true
                else loop (left :: right :: rest)

        loop [tree]

    printfn "Wyszukiwanie iteracyjne: %d %b" 6 (containsIter 6 tree)
    printfn "Wyszukiwanie iteracyjne: %d %b" 7 (containsIter 7 tree)