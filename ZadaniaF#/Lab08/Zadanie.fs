module Lab08.Zadanie

type LinkedList<'T> =
    | Empty
    | Node of 'T * LinkedList<'T>

module LinkedList =

    // 1. Tworzenie listy łączonej z List<'T>
    let rec fromList lst =
        match lst with
        | [] -> Empty
        | x :: xs -> Node(x, fromList xs)

    // Wyświetlanie listy
    let printList list =
        let rec loop l =
            match l with
            | Empty -> ()
            | Node(v, next) ->
                printf "%A " v
                loop next
        loop list
        printfn ""

    // 2. Sumowanie elementów (int)
    let rec sumList list =
        match list with
        | Empty -> 0
        | Node(v, next) -> v + sumList next

    // 3. Min i max
    let minMax list =
        let rec loop l minVal maxVal =
            match l with
            | Empty -> (minVal, maxVal)
            | Node(v, next) ->
                loop next (min minVal v) (max maxVal v)

        match list with
        | Empty -> failwith "Lista pusta"
        | Node(v, next) -> loop next v v

    // 4. Odwracanie listy
    let reverse list =
        let rec loop l acc =
            match l with
            | Empty -> acc
            | Node(v, next) -> loop next (Node(v, acc))
        loop list Empty

    // 5. Sprawdzanie obecności elementu
    let rec contains x list =
        match list with
        | Empty -> false
        | Node(v, next) -> v = x || contains x next

    // 6. Szukanie indeksu (unia z dyskryminatorem)
    type IndexResult =
        | Found of int
        | NotFound

    let findIndex x list =
        let rec loop l idx =
            match l with
            | Empty -> NotFound
            | Node(v, next) ->
                if v = x then Found idx
                else loop next (idx + 1)
        loop list 0

    // 7. Liczenie wystąpień
    let rec countOccurrences x list =
        match list with
        | Empty -> 0
        | Node(v, next) ->
            (if v = x then 1 else 0) + countOccurrences x next

    // 8. Łączenie dwóch list
    let rec append l1 l2 =
        match l1 with
        | Empty -> l2
        | Node(v, next) -> Node(v, append next l2)

    // 9. Porównanie dwóch list int → bool list
    let compareLists l1 l2 =
        let rec loop a b =
            match a, b with
            | Empty, Empty -> Empty
            | Node(x, nx), Node(y, ny) ->
                Node(x > y, loop nx ny)
            | _ -> failwith "Listy mają różną długość"
        loop l1 l2

    // 10. Filtrowanie elementów
    let filter predicate list =
        let rec loop l acc =
            match l with
            | Empty -> reverse acc
            | Node(v, next) ->
                if predicate v then loop next (Node(v, acc))
                else loop next acc
        loop list Empty

    // 11. Usuwanie duplikatów
    let removeDuplicates list =
        let rec loop l seen acc =
            match l with
            | Empty -> reverse acc
            | Node(v, next) ->
                if contains v seen then
                    loop next seen acc
                else
                    loop next (Node(v, seen)) (Node(v, acc))
        loop list Empty Empty

    // 12. Podział listy wg warunku
    let partition predicate list =
        let rec loop l yes no =
            match l with
            | Empty -> (reverse yes, reverse no)
            | Node(v, next) ->
                if predicate v then loop next (Node(v, yes)) no
                else loop next yes (Node(v, no))
        loop list Empty Empty

open System
open LinkedList

let readUserList () =
    printf "Podaj liczby oddzielone spacjami: "
    Console.ReadLine()
        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    |> Array.map int
    |> Array.toList
    |> LinkedList.fromList

let displayMenu () =
    printfn "\nMENU:"
    printfn "1. Wyświetl listę"
    printfn "2. Suma elementów"
    printfn "3. Min i Max"
    printfn "4. Odwróć listę"
    printfn "5. Sprawdź obecność elementu"
    printfn "6. Znajdź indeks elementu"
    printfn "7. Zlicz wystąpienia elementu"
    printfn "8. Usuń duplikaty"
    printfn "0. Wyjście"
    printf "Wybór: "
    Console.ReadLine()

let run() =
    let mutable userList = readUserList()
    let mutable running = true

    while running do
        match displayMenu() with
        | "1" ->
            printList userList
        | "2" ->
            printfn "Suma: %d" (sumList userList)
        | "3" ->
            let (mn, mx) = minMax userList
            printfn "Min: %d  Max: %d" mn mx
        | "4" ->
            userList <- reverse userList
            printfn "Lista odwrócona."
        | "5" ->
            printf "Podaj wartość: "
            let x = int (Console.ReadLine())
            printfn "Wynik: %b" (contains x userList)
        | "6" ->
            printf "Podaj wartość: "
            let x = int (Console.ReadLine())
            match findIndex x userList with
            | Found i -> printfn "Indeks: %d" i
            | NotFound -> printfn "Nie znaleziono"
        | "7" ->
            printf "Podaj wartość: "
            let x = int (Console.ReadLine())
            printfn "Liczba wystąpień: %d" (countOccurrences x userList)
        | "8" ->
            userList <- removeDuplicates userList
            printfn "Duplikaty usunięte."
        | "0" ->
            running <- false
        | _ ->
            printfn "Niepoprawna opcja."

