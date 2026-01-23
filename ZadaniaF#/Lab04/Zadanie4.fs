module Lab04.Zadanie4

type Student = {
        Name: string
        Age: int
        Grade: float
    }

let run() =
    let studentList = [
        { Name = "Jan"; Age = 20; Grade = 4.5 }
        { Name = "Anna"; Age = 22; Grade = 3.8 }
        { Name = "Piotr"; Age = 19; Grade = 4.2 }
        { Name = "Kasia"; Age = 21; Grade = 5.0}
    ]

    let over4Grade = studentList |> List.filter (fun s -> s.Grade >= 4.0)

    let increasedAge = studentList |> List.map (fun s -> { s with Age = s.Age + 1 })

    printfn "Studenci z oceną co najmniej 4.0: "
    over4Grade |> List.iter (fun s -> printfn "%s, Wiek: %d, Ocena: %f" s.Name s.Age s.Grade)
    printfn "\nStudenci po zwiększeniu wieku o 1: "
    increasedAge |> List.iter (fun s -> printfn "%s, Wiek: %d, Ocena: %f" s.Name s.Age s.Grade)