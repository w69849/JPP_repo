module Lab07.Zadanie1

open System

type Book(title: string, author: string, pages: int) =
    member this.Title = title
    member this.Author = author
    member this.Pages = pages

    member this.GetInfo() =
        sprintf "Tytuł: %s, Autor: %s, Liczba stron: %d" this.Title this.Author this.Pages

type User(name: string) =
    let mutable borrowedBooks : Book list = []

    member this.Name = name

    member this.BorrowBook(book: Book) =
        borrowedBooks <- book :: borrowedBooks
        printfn "Użytkownik %s wypożyczył książkę: %s" this.Name book.Title

    member this.ReturnBook(book: Book) =
        if borrowedBooks |> List.exists (fun b -> b.Title = book.Title) then
            borrowedBooks <- borrowedBooks |> List.filter (fun b -> b.Title <> book.Title)
            printfn "Użytkownik %s zwrócił książkę: %s" this.Name book.Title
        else
            printfn "Użytkownik %s nie posiada książki: %s" this.Name book.Title

    member this.ListBorrowedBooks() =
        if borrowedBooks.IsEmpty then
            printfn "Użytkownik %s nie wypożyczył żadnych książek." this.Name
        else
            printfn "Książki wypożyczone przez %s:" this.Name
            borrowedBooks |> List.iter (fun b -> printfn " - %s" (b.GetInfo()))

type Library() =
    let mutable books : Book list = []

    member this.AddBook(book: Book) =
        books <- book :: books
        printfn "Dodano książkę do biblioteki: %s" book.Title

    member this.RemoveBook(book: Book) =
        if books |> List.exists (fun b -> b.Title = book.Title) then
            books <- books |> List.filter (fun b -> b.Title <> book.Title)
            printfn "Usunięto książkę z biblioteki: %s" book.Title
        else
            printfn "Nie znaleziono książki w bibliotece: %s" book.Title

    member this.ListBooks() =
        if books.IsEmpty then
            printfn "Biblioteka jest pusta."
        else
            printfn "Aktualny stan biblioteki:"
            books |> List.iter (fun b -> printfn " - %s" (b.GetInfo()))

    member this.Contains(book: Book) =
        books |> List.exists (fun b -> b.Title = book.Title)

    member this.BorrowBook(book: Book, user: User) =
        if this.Contains(book) then
            this.RemoveBook(book)
            user.BorrowBook(book)
        else
            printfn "Książka %s nie jest dostępna w bibliotece." book.Title

    member this.ReturnBook(book: Book, user: User) =
        user.ReturnBook(book)
        this.AddBook(book)

let run() =
    let library = Library()
    let user = User("Jan Kowalski")

    let book1 = Book("Władca Pierścieni", "J.R.R. Tolkien", 420)
    let book2 = Book("Pan Tadeusz", "Adam Mickiewicz", 340)
    let book3 = Book("Wiedźmin", "Andrzej Sapkowski", 360)

    library.AddBook(book1)
    library.AddBook(book2)
    library.AddBook(book3)

    printfn ""
    library.ListBooks()
    printfn ""

    library.BorrowBook(book1, user)
    library.BorrowBook(book2, user)

    printfn ""
    library.ListBooks()
    printfn ""
    user.ListBorrowedBooks()
    printfn ""

    library.ReturnBook(book1, user)

    printfn ""
    library.ListBooks()
    printfn ""
    user.ListBorrowedBooks()