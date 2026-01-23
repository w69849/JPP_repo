module Lab07.Zadanie2

open System

type BankAccount(accountNumber: string, initialBalance: decimal) =
    let mutable balance = initialBalance

    member this.AccountNumber = accountNumber
    member this.Balance = balance

    member this.Deposit(amount: decimal) =
        if amount <= 0m then
            printfn "Kwota wpłaty musi być większa od zera."
        else
            balance <- balance + amount
            printfn "Wpłacono %.2f na konto %s. Nowe saldo: %.2f" amount this.AccountNumber balance

    member this.Withdraw(amount: decimal) =
        if amount <= 0m then
            printfn "Kwota wypłaty musi być większa od zera."
        elif amount > balance then
            printfn "Brak wystarczających środków na koncie %s." this.AccountNumber
        else
            balance <- balance - amount
            printfn "Wypłacono %.2f z konta %s. Nowe saldo: %.2f" amount this.AccountNumber balance

type Bank() =
    let mutable accounts : Map<string, BankAccount> = Map.empty

    member this.CreateAccount(accountNumber: string, initialBalance: decimal) =
        if accounts.ContainsKey(accountNumber) then
            printfn "Konto o numerze %s już istnieje." accountNumber
        else
            let account = BankAccount(accountNumber, initialBalance)
            accounts <- accounts.Add(accountNumber, account)
            printfn "Utworzono konto: %s z saldem początkowym %.2f" accountNumber initialBalance

    member this.GetAccount(accountNumber: string) =
        match accounts.TryFind(accountNumber) with
        | Some acc -> 
            printfn "Znaleziono konto %s. Saldo: %.2f" acc.AccountNumber acc.Balance
            Some acc
        | None ->
            printfn "Nie znaleziono konta: %s" accountNumber
            None

    member this.UpdateAccount(accountNumber: string, newBalance: decimal) =
        match accounts.TryFind(accountNumber) with
        | Some acc ->
            if newBalance < 0m then
                printfn "Saldo nie może być ujemne."
            else
                let diff = newBalance - acc.Balance
                if diff > 0m then acc.Deposit(diff)
                elif diff < 0m then acc.Withdraw(-diff)
                else printfn "Saldo konta %s pozostało bez zmian." accountNumber
        | None ->
            printfn "Nie można zaktualizować. Konto %s nie istnieje." accountNumber

    member this.DeleteAccount(accountNumber: string) =
        if accounts.ContainsKey(accountNumber) then
            accounts <- accounts.Remove(accountNumber)
            printfn "Usunięto konto: %s" accountNumber
        else
            printfn "Nie znaleziono konta do usunięcia: %s" accountNumber

    member this.ListAccounts() =
        if accounts.IsEmpty then
            printfn "Brak kont w banku."
        else
            printfn "Lista kont w banku:"
            accounts
            |> Map.iter (fun _ acc ->
                printfn " - Konto: %s | Saldo: %.2f" acc.AccountNumber acc.Balance)

let run() =
    let bank = Bank()

    bank.CreateAccount("Account1", 1000m)
    bank.CreateAccount("Account2", 500m)

    printfn ""
    bank.ListAccounts()
    printfn ""

    let acc1 = bank.GetAccount("Account1")
    printfn ""

    match acc1 with
    | Some account ->
        account.Deposit(250m)
        account.Withdraw(100m)
    | None -> ()

    printfn ""

    bank.UpdateAccount("Account2", 1200m)
    printfn ""

    bank.ListAccounts()
    printfn ""

    bank.DeleteAccount("Account1")
    printfn ""

    bank.ListAccounts()
