Module Module1
    Sub Main()
        ' Variable for the menu choice
        Dim choice As String = ""

        ' Keep running until the user types 4
        While choice <> "4"

            ' Clear the screen to make it look neat
            Console.Clear()
            Console.WriteLine("1. Payroll Program")
            Console.WriteLine("2. Loan Qualifier")
            Console.WriteLine("3. Grade Calculator")
            Console.WriteLine("4. Exit")
            Console.Write("Please Enter Option: ")
            choice = Console.ReadLine()

            Console.WriteLine() ' Skip a line

            ' --- OPTION 1: PAYROLL ---
            If choice = "1" Then
                ' Ask for hours
                Console.Write("Enter hours worked: ")
                Dim hours As Double = CDbl(Console.ReadLine())

                ' Ask for rate
                Console.Write("Enter hourly rate: ")
                Dim rate As Double = CDbl(Console.ReadLine())

                Dim totalPay As Double

                ' Check for overtime
                If hours > 40 Then
                    Dim regularPay As Double = 40 * rate
                    Dim overtimeHours As Double = hours - 40
                    ' Calculate overtime at 1.5 times
                    Dim overtimePay As Double = overtimeHours * (rate * 1.5)
                    totalPay = regularPay + overtimePay
                Else
                    ' Normal pay
                    totalPay = hours * rate
                End If

                Console.WriteLine("Total Gross Pay is: $" & totalPay)

                ' --- OPTION 2: LOAN CHECKER ---
            ElseIf choice = "2" Then
                ' Ask for salary
                Console.Write("Enter your annual salary: ")
                Dim salary As Double = CDbl(Console.ReadLine())

                ' Ask for years
                Console.Write("Enter years on the job: ")
                Dim years As Integer = CInt(Console.ReadLine())

                ' Check logic
                If salary >= 30000 Then
                    If years >= 2 Then
                        Console.WriteLine("You qualify for the loan.")
                    Else
                        Console.WriteLine("You must have been on your current job for at least two years to qualify.")
                    End If
                Else
                    Console.WriteLine("You must earn at least $30,000 per year to qualify.")
                End If

                ' --- OPTION 3: GRADES ---
            ElseIf choice = "3" Then
                ' Ask for score
                Console.Write("Enter the test score: ")
                Dim score As Double = CDbl(Console.ReadLine())
                Dim letterGrade As String

                ' Check grade
                If score >= 90 Then
                    letterGrade = "A"
                ElseIf score >= 80 Then
                    letterGrade = "B"
                ElseIf score >= 70 Then
                    letterGrade = "C"
                ElseIf score >= 60 Then
                    letterGrade = "D"
                Else
                    letterGrade = "F"
                End If

                Console.WriteLine("The grade is: " & letterGrade)

                ' --- OPTION 4: EXIT ---
            ElseIf choice = "4" Then
                Console.WriteLine("Goodbye!")

                ' --- ERROR ---
            Else
                Console.WriteLine("That was not a valid choice.")
            End If

            ' Pause so the user can see the answer
            If choice <> "4" Then
                Console.WriteLine()
                Console.WriteLine("Press Enter to continue...")
                Console.ReadLine()
            End If

        End While
    End Sub
End Module